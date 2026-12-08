## Join rows and columns

Two stones that share a row, or a column, are partners. A stone can be removed while it still has a partner on the plane. Look at a group of stones that are linked through partners, directly or through other stones. Every stone in that group can be removed except one: the last one left has no partner to go with.

So the answer is the number of stones minus the number of groups.

To find the groups, treat each row and each column as a node. Each stone joins its row node to its column node. Two stones that are in the same group end up joined through a chain of rows and columns. A union-find structure joins nodes quickly and tells you which nodes are already joined. After all the stones are joined, count the distinct roots among the rows and columns that hold stones. That count is the number of groups.

Each join costs almost constant time, so the whole pass is O(n α(n)) time, where α is the inverse Ackermann function, which grows very slowly. Space is O(n).

On the first example, `[[3, 1], [3, 4], [7, 4]]`:

| Stone | Joins | Groups so far |
|---|---|---|
| (3, 1) | row 3 with column 1 | 1 |
| (3, 4) | row 3 with column 4, so column 1 and column 4 join | 1 |
| (7, 4) | row 7 with column 4 | 1 |

There is one group of three stones. The answer is 3 - 1 = 2.
