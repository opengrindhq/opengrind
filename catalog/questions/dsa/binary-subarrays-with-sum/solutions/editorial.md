## Count running totals

Let the running total after position `i` be the sum of the first `i` elements, with the total before any element being zero. A stretch from position `a` to position `b` sums to the goal exactly when the running total at `b` is the goal more than the running total at `a`.

So walk the array once. Keep a table that counts how many times each running total has appeared so far. Before any element is read, the table holds one entry, for the total zero, since the empty start counts. At each element, add to the answer the count stored for the current total minus the goal, because each earlier total at that value starts a stretch that ends here. Then add the current total to the table.

Each element costs one table lookup and one table update, so the walk is O(n) time. The table holds at most one entry per running total, so the space is O(n).

On the first example, `nums = [1, 1, 0, 1]` with goal 2:

| Element | Running total | Earlier totals at total minus 2 | Answer |
|---|---|---|---|
| start | 0 | none yet | 0 |
| 1 | 1 | none (needs -1) | 0 |
| 1 | 2 | one at 0 | 1 |
| 0 | 2 | one at 0 | 2 |
| 1 | 3 | one at 1 | 3 |

The answer is 3.
