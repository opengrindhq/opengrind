## Explore from each query's start station

For each query, run a depth-first search from `s` to find every station it can reach. If `t` is not among them, the answer is -1. Otherwise, every link inside that reachable piece can be walked: go to each link, cross it, and come back, then end at `t`. The cheapest walk therefore uses every link in the piece, and its cost is the AND of their weights. The search costs O(n + m) per query, so the total is O(q * (n + m)) time and O(n + m) space. This is correct, but it searches the same piece again for every query.

## Merge stations with a union-find that keeps the AND

Two facts make a single pass enough. First, a walk can use any link in its piece of stations. Second, AND only clears bits: adding a link can never raise the cost of a piece. So each piece has one value, the AND of all its link weights, and that value is the answer for any pair of its stations.

Keep a union-find over the stations. Each set stores its AND, starting from all bits set, which is the identity for AND. For each link `[u, v, w]`, find both sets. If they differ, merge them and set the merged value to the two stored values ANDed with `w`. If they are the same set, AND `w` into its value. For a query `[s, t]`, the answer is -1 if the two stations have different roots, and otherwise the value stored at that root.

Every weight is at most 10^5, which fits in 17 bits, so all 17 bits set is a safe starting value. The time is O((n + m + q) α(n)), which is effectively linear, and the space is O(n).

Walkthrough on `n = 5`, links `[0, 1, 12]`, `[1, 2, 10]`, `[3, 4, 9]`. Link 0-1 merges two single stations, and the stored value becomes 12. Link 1-2 merges station 2 into that set, and the value becomes 12 AND 10 = 8. Link 3-4 gives the other piece the value 9. The query `[0, 2]` is in the first piece, so the answer is 8. The query `[0, 4]` has different roots, so the answer is -1. The query `[3, 4]` is in the second piece, so the answer is 9.
