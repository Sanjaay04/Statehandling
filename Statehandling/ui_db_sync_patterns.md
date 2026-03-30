# UI and Database Synchronization in Blazor

Handling the synchronization between the user interface (client-side) and your database (server-side) is a critical part of state management. Below are the best practices for common scenarios.

---

## 24. What to do when UI doesn’t match the database
When the user triggers an action that changes data in the database, but the UI remains stale, here are the three primary strategies:

### A. Re-fetch Data (Simplest / Most Reliable)
After the database operation completes, simply call your data-loading method again.
```csharp
private async Task OnSaveCompleted()
{
    await LoadDataFromDatabase(); // Re-runs the DB query
    StateHasChanged(); // Explicitly tells Blazor to re-render
}
```
*   **Pros**: Guaranteed consistency.
*   **Cons**: Extra network overhead.

### B. Use an Observable State Pattern (Reactive)
Instead of individual components managing data, use a shared service (like the `AppState.cs` in this POC) that emits events when data changes.
```csharp
// In a shared service
public void NotifyDataChanged() => OnChange?.Invoke();

// In the UI Component
protected override void OnInitialized()
{
    StateContainer.OnChange += StateHasChanged; // Automatically refreshes UI when anyone updates the service
}
```

### C. Optimistic UI Updates (High Performance)
Update the local list **before** the server confirms success. If the server fails, "roll back" the change and show an error.
*   **Pros**: UI feels instantaneous.
*   **Cons**: Complex to implement "undo" logic for failures.

---

## 25. How to update UI after deleting data
When a user deletes a row or an item, there are two main ways to reflect this in the UI:

### A. Mutate the Local Collection (Smooth Experience)
Instead of reloading the entire list from the database, remove the item from your local list. This is much faster.
```csharp
private async Task DeleteItem(int id)
{
    var response = await Http.DeleteAsync($"api/items/{id}");
    
    if (response.IsSuccessStatusCode)
    {
        // Find and remove the item locally
        var itemToRemove = items.FirstOrDefault(i => i.Id == id);
        if (itemToRemove != null)
        {
            items.Remove(itemToRemove);
            StateHasChanged(); // UI updates instantly without a full page reload
        }
    }
}
```

### B. Use the `@key` Directive (Crucial for Performance)
When rendering lists, always use `@key`. It helps Blazor understand exactly which item was removed from the DOM, preventing "ghost" data or incorrect rendering artifacts.
```html
@foreach (var item in items)
{
    <div @key="item.Id">
        @item.Name
        <button @onclick="() => DeleteItem(item.Id)">Delete</button>
    </div>
}
```

### C. Manual `StateHasChanged()`
If the delete logic is inside a service or a child component that doesn't trigger a re-render in the parent automatically, you must manually call `StateHasChanged()`.

---

> [!TIP]
> **Pessimistic vs. Optimistic**: 
> - **Pessimistic**: Wait for DB confirmation $\rightarrow$ then update UI. (Safest)
> - **Optimistic**: Update UI $\rightarrow$ then update DB. (Fastest)
