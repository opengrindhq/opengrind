You are given the head of a singly linked list of integers, an integer `value` and a position `k`. Insert one new node holding `value` so that exactly `k` of the list's nodes come before it. Positions count from 0.

<figure data-figure="question"></figure>

If `k` is 0, the new node becomes the head. If `k` equals the length of the list, the new node goes at the end. The other nodes keep their order.

Return the head of the resulting list. The list can be empty, and values can repeat.

## Constraints

- `0 <= length of the list <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- `-10^9 <= value <= 10^9`
- `0 <= k <= length of the list`
