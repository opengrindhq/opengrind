You are given `n` items. Item `i` has cost `costs[i]` and type `types[i]`, where the type is 0 or 1.

You have a budget `budget`. Each item can be selected at most once. If you select at least one item of type 1, you also pay a one-time fee of `fee`, paid once however many type-1 items you select. Selecting only type-0 items costs no fee.

The amount paid is the total cost of the selected items, plus `fee` when a type-1 item is selected. That amount must not exceed `budget`.

Return the largest number of items you can select.

## Constraints

- `1 <= costs.length == types.length <= 10^5`
- `0 <= costs[i] <= 10^4`
- `types[i]` is 0 or 1
- `0 <= budget <= 10^9`
- `0 <= fee <= 10^9`
