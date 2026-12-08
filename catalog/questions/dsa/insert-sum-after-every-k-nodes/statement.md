Take a singly linked list of integers and a positive integer `k`. Scan from the head. Each time you have passed `k` nodes, place a fresh node directly after the `k`-th one, holding the total of those `k` values. New nodes never join a later group.

When the scan ends with between one and `k - 1` nodes unpaired, place one last node at the tail that holds their total. A list that ends exactly at a group boundary gets nothing extra.

Hand back the head. An empty input yields an empty result.

## Constraints

- `0 <= length of the list <= 500000`
- `-1000 <= value <= 1000`
- `1 <= k <= 1000000`
