## Stack of count tables

Read the formula from left to right and keep a stack of count tables. The bottom table holds the final totals. Each open bracket pushes a new empty table, and each closing bracket pops one.

- A name followed by an optional count adds that count to the table on top.
- An open bracket pushes a new table.
- A closing bracket reads its count, pops the top table, multiplies every total in it by the count, and adds the results to the table below.

At the end, the bottom table holds every total. Sort the names, and write each name with its total when the total is more than 1. Each character is read once. A closing bracket merges the distinct names of its own group, so with `k` distinct names the merges cost at most O(n × k) in total, and the final sort O(k log k). There can be as many tables as open brackets, but together they hold at most one entry per name read, so the space is O(n).

Take `(NaCl)2Na`:

| Step | Read | Stack (top last) | Action |
|---|---|---|---|
| 1 | `(` | `{}`, `{}` | push a new table |
| 2 | `Na` | `{}`, `{Na: 1}` | add 1 to Na |
| 3 | `Cl` | `{}`, `{Na: 1, Cl: 1}` | add 1 to Cl |
| 4 | `)2` | `{Na: 2, Cl: 2}` | pop, multiply by 2, add below |
| 5 | `Na` | `{Na: 3, Cl: 2}` | add 1 to Na |

The table is `{Na: 3, Cl: 2}`. Sorted, Cl comes before Na, so the answer is `Cl2Na3`.
