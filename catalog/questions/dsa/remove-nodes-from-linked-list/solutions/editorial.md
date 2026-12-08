## Scan the rest of the list for each node

Copy the values out of the list. For each value, look at every value after it. If none of them is strictly bigger, the node stays. Build a new list from the kept values.

This is correct, since each node's fate depends only on what comes after it. But for each of the n nodes it scans up to n values, so the time is O(n²). At 10^5 nodes that is far too many steps. The space is O(n) for the copied values.

## Reverse, keep the running largest, reverse back

Walk from the end of the list instead. Reverse the list first, so the end becomes the front. Then walk it, keeping the largest value seen so far. When a node's value is at least that largest value, nothing after it is bigger, so it stays. Link each kept node onto the front of a new list. Walking backwards and linking at the front puts the kept nodes back in their original order.

Each node is visited a constant number of times, so the time is O(n). The reversal and the new links reuse the nodes, so the extra space is O(1).

On the first example, `[4, 7, 1, 6, 6, 2]`:

| Node | Largest value after it | Keep? |
|---|---|---|
| 4 | 7 | no |
| 7 | 6 | yes |
| 1 | 6 | no |
| 6 (first of two) | 6 | yes, equal is not greater |
| 6 (second of two) | 2 | yes |
| 2 | none | yes |

The kept nodes are `7, 6, 6, 2`.
