## Rescan the rules for each number

Fill the row order from the top. Each round, look at every row rule. A number is blocked if some unplaced number must sit above it. Take the smallest number that is not blocked and place it next in the order. If every unplaced number is blocked, the rules contain a loop, and no grid exists.

Do the same for the columns. Each round rescans all the rules, so one order costs O(k × (n + k)) time. With 400 numbers and 10,000 rules that is about four million steps for the rows and as many for the columns, which is still fine at these limits. The next approach does the same work in one pass over the rules.

## Two topological orders

The row rules and the column rules are two separate sets of "must come before" facts. Each set is a graph: an arrow from `a` to `b` for a rule that `a` sits above `b`. A valid order exists exactly when the graph has no loop.

Sort each graph the standard way. Count, for each number, how many rules still point at it. Start a queue with the numbers that have no such rule. Take a number off the queue, add it to the order, and remove one count from each number it points at. A number whose count reaches zero joins the queue. If the order ends with fewer than k numbers, there is a loop, and the answer is empty.

With the row order and the column order in hand, number `v` goes at row position `rowOf[v]` and column position `colOf[v]`. Every row rule holds because `a` comes earlier in the row order, and every column rule holds for the same reason.

For the rules `3 above 1`, `3 above 2` and `2 left of 1` on `k = 3`: the row order is `3, 1, 2`, and the column order is `2, 3, 1`. Place 3 at row 0, column 1; place 1 at row 1, column 2; place 2 at row 2, column 0. The grid is `[[0,3,0],[0,0,1],[2,0,0]]`.

Time is O(k + n + m) for the rules, and the space is the same. That is linear in the input.
