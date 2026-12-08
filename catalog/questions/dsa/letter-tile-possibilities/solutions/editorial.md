## List every row and keep the distinct ones

Build every row of every length, using each tile at most once. Put each row in a set, which drops repeats, and return the set's size.

This is correct. With at most seven tiles there are only about 13,700 orderings of the tiles, so it runs quickly. The cost grows with n × n!, so it would not scale past this limit.

## Grow rows one tile at a time

Keep a count of how many tiles of each letter are left. Starting from the empty row, try each letter that still has a tile. Each choice makes one new row, so count it, then grow that row further. Put the tile back before trying the next letter.

Trying each letter once per step, not once per tile, is what stops identical tiles from making the same row twice. The search reaches each distinct row exactly once.

## Count arrangements for each set of letter counts

Any row uses some number of tiles of each letter. Pick those numbers first. If a row uses `c1` of one letter, `c2` of another, and so on, its length is `L = c1 + c2 + ...`. Its distinct orders are `L! / (c1! × c2! × ...)`, because identical letters swap without changing the row.

Add that over every set of counts, skipping the set where every count is zero.

On the example `QQRS`, where Q appears twice and R and S once:

| Length | Sets of counts | Rows |
|---|---|---|
| 1 | Q, R, S | 1 + 1 + 1 = 3 |
| 2 | QQ; QR; QS; RS | 1 + 2 + 2 + 2 = 7 |
| 3 | QQR; QQS; QRS | 3 + 3 + 6 = 12 |
| 4 | QQRS | 4! / 2! = 12 |

The total is 3 + 7 + 12 + 12 = 34.

Complexity: the number of count choices is the product of (count + 1) over the letters, which is at most 128 for seven tiles, so it is quick. It uses O(n) space for the counts.
