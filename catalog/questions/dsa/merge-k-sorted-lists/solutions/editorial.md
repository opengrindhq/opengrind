## Fold the lists in one at a time

Start with an empty result. Merge the first list into it, then the second into that, and so on. Merging two sorted lists is a single walk over both. This is always correct.

The cost comes from the repeats. Once the result holds many values, each new list can walk over a large part of them again. With `k` lists and `N` values in total, that is O(k * N) time. It passes the limits here, but the work grows with every list added, and it is the first plan to fail on bigger inputs. The space is O(1), since the nodes are relinked in place and only the result so far is kept.

## Merge in rounds of pairs

Put the lists in a row. In one round, merge the first with the second, the third with the fourth, and so on. An odd list at the end waits for the next round. Each round roughly halves the number of lists. Repeat until one list is left.

Take `[[2, 8, 9], [1, 4], [3, 7]]`. Round one merges `[2, 8, 9]` with `[1, 4]` into `[1, 2, 4, 8, 9]`, and carries `[3, 7]` over. Round two merges `[1, 2, 4, 8, 9]` with `[3, 7]` into `[1, 2, 3, 4, 7, 8, 9]`.

Each round walks every node once, and there are about log k rounds, so the time is O(N log k). The merging only relinks existing nodes. The extra space is the row of list heads, which is O(k).
