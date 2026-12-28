## Grow from every pair of starts

A pair can begin at a different place in each string, and it can have any length. So there are many pairs, and most of them don't count.

The plain way is to try them all. Pick a start `i` in `s` and a start `j` in `t`. Then walk right in both strings together, one letter at a time, and keep a count of the positions that differ. Each length reached while that count is exactly one is a pair. At the second difference, stop. A longer pair from the same starts would keep both differences.

The picture below runs this on `abc` and `cba`. Red letters are a second difference, where a walk stops. Watch the last step: it compares two letters that the first step already compared.

<figure data-figure="every-start"></figure>

This is correct, because every pair has a start in each string. But the walks repeat each other. With lengths `n` and `m` there are `n × m` pairs of starts, and a walk can be as long as the shorter string. The time is O(n · m · min(n, m)), and the space is O(1).

## Count the matches around each difference

Don't ask where a pair starts. Ask where its one difference is.

Pick a letter of `s` and a letter of `t` that differ, and let that be the difference. Then every other position in the pair must hold two equal letters. So the pair can stretch left only while the letters match, and right only while they match.

The picture below does this for the second letters of `noon` and `neon`. One letter matches on the left, so there are 2 places to start: at the difference, or one letter earlier. Two letters match on the right, so there are 3 places to end.

<figure data-figure="one-difference"></figure>

Any start goes with any end, so we multiply. One difference gives 2 × 3 = 6 pairs, with no walk over each of them.

### Count the matching letters once

Now we need those two counts for every pair of letters. Call them `before` and `after`, and keep each in a table with a row for each letter of `s` and a column for each letter of `t`.

`before[i][j]` is how many letters match just before `s[i]` and `t[j]`. If the two letters just before them are equal, it is one more than the count for those two letters. That count is one row up and one column left. If they differ, it is 0. Filling a table from smaller answers like this is called dynamic programming.

The picture below fills it. Watch the last step: it adds to a match already found, and never walks back.

<figure data-figure="letters-before"></figure>

`after[i][j]` is the mirror image, filled from the last letters back to the first. It counts matching letters starting at `s[i]` and `t[j]` themselves. So the letters after a difference at `i` and `j` are counted in `after[i + 1][j + 1]`.

### Add up the differences

For each pair of letters that differ, multiply `before[i][j] + 1` places to start by `after[i + 1][j + 1] + 1` places to end. Add the products. The picture below does this for every difference in `noon` and `neon`. The blue and green cells are the two counts it reads.

<figure data-figure="each-difference"></figure>

### Why nothing is missed

A pair that counts has exactly one difference. So it is counted for that pair of letters and for no other. Its start and its end are one of the choices we multiplied, because every other position matches.

### The traps

Equal letters can't be the difference. Without that check, `q` and `q` give 1, but the answer is 0.

The plus one is the choice to stretch by no letters. Without it, `ab` and `ac` give 0, but the answer is 4.

### The cost

Each table has about `n × m` cells, and so does the last pass. Each cell takes constant work, so the time is O(n · m). The two tables take O(n · m) space.
