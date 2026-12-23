## Try every split

Read `s3` from the left. Each letter must be the next unused letter of `s1` or of `s2`. When both offer the same letter, nothing says which one to use.

A tempting rule is to take it from `s1` whenever it fits. The picture below tries that on `s1 = ab`, `s2 = aac` and `s3 = aacab`.

<figure data-figure="greedy"></figure>

So don't guess. Take the letter from `s1`, and see whether the rest can be made. If it can't, come back and take the letter from `s2`.

The picture below steps through that search. Each box is one call, named by how many letters of `s1` and of `s2` are used. Watch for a box that comes up twice.

<figure data-figure="every-choice"></figure>

This is correct, because a call says no only after every letter that fits has been tried. The lengths are checked first: if they don't add up, no weave can use every letter.

### Why it is slow

The box that repeats got there by two paths: a letter from `s1` then one from `s2`, or the other way round. The letters left are the same, so the answer is the same. The search doesn't know that and does the work again.

Take two strings of a hundred `a`s, and an `s3` that is all `a`s but for a last `b`. While both strings have letters left, each letter fits either way. For lengths `m` and `n`, that is up to O(2^(m + n)) time. The space is O(m + n), for the calls still open.

## Fill a table of prefix pairs

Only the two counts matter, not the order the letters were taken in. So there are just `(m + 1) × (n + 1)` different questions. Answer each one once and keep it in a table.

The cell for `i` and `j` says whether the first `i` letters of `s1` and the first `j` of `s2` can make the first `i + j` letters of `s3`. The last of those letters came from one of two places:

- **From `s1`.** The cell above must be true, and the `i`th letter of `s1` must be that letter.
- **From `s2`.** The cell to the left must be true, and the `j`th letter of `s2` must be that letter.

One way is enough. The picture below fills the table for the same three strings. Going down uses a letter of `s1`, going right a letter of `s2`. Watch for a cell where a letter fits but the answer is still false.

<figure data-figure="table"></figure>

It is correct, because every weave ends with a letter from `s1` or from `s2`, and each cell checks both. A letter that fits is not enough by itself: the letters before it must work too. This is dynamic programming.

### Keep one row

A cell reads only the cell above and the cell to its left. So the code keeps a single row, `dp`, and writes each new row over the old one.

<figure data-figure="one-row"></figure>

The order matters. `dp[j]` must be read before it is written, because its old value is the cell above.

### The traps

- **Comparing letters without their order.** `ab`, `cd` and `abdc` hold the same letters, but `d` comes before `c`, so the answer is false.
- **Forgetting the first box of each row.** It uses letters of `s1` only, and it can turn false partway down. Test `first-box-turns-false` catches this.

### The cost

There are `(m + 1) × (n + 1)` cells, and each takes two comparisons. That is O(m · n) time, about 10,000 cells at the limits. One row of `n + 1` boxes is O(n) space.
