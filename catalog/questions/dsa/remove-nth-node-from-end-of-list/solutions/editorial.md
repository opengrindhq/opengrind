## Remember every node, then go back

Walk the list once and store each node in a list, starting with a placeholder node in front of the head. The node just before the target is `n + 1` places from the end of this stored list, because the target itself is `n` places from the end. Point that node past the target. One walk and O(n) extra space.

## Count the length, then walk to the spot

Walk the list once to count its `L` nodes. The node to remove is the `L - n + 1`-th node from the front. Walk `L - n` steps from a placeholder in front of the head, and unlink the node after that spot. Two walks, O(1) extra space.

## Two markers, one walk

Put a placeholder node in front of the head. Move a lead marker `n + 1` steps ahead of the placeholder. Now move the lead and a lag marker together, one step at a time, until the lead is past the last node. The lag marker is then just in front of the node to remove, so unlink it.

Take `[4, 9, 2, 7, 3, 8]` with `n = 3`. The lead starts 4 steps on, at the node `7`. The lag starts at the placeholder. Moving both forward together, the lead passes the last node `8` after three steps, when the lag stands on `2`. Its next node is `7`, which is the third node from the end, so it is unlinked.

| Step | Lead at | Lag at |
|---|---|---|
| Start, lead moved 4 steps | 7 | placeholder |
| Both move | 3 | 4 |
| Both move | 8 | 9 |
| Both move, lead passes the end | none | 2 |

Each node is visited once, so the time is O(n), and only the two markers are extra, so the space is O(1).
