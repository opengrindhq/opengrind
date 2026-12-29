## Count every substring

Two things are unknown at once: which piece of the string to take, and which two digits to compare in it.

The simplest way tries everything. Pick a start, add one digit at a time, and keep a count for each of the five digits. Once the piece holds `k` digits, compare every digit that has an odd count with every digit that has an even one.

The picture below does this for `2332222` with `k = 2`. We name the places between digits as cuts, from 0 before the first digit to 7 after the last. A piece runs from one cut to another, so each piece is one cell of the grid.

<figure data-figure="every-piece"></figure>

The best piece is the whole string. It has five 2s and no 0, and the missing 0 counts as even. So the gap is 5.

This is correct, because no piece and no pair is skipped. But 30,000 digits have about 450 million pieces, and each needs up to 25 comparisons. That is O(n²) time and O(1) space, which is too slow.

## Sweep the right end for each pair of digits

There are only five digits, so there are only 5 × 4 = 20 ordered pairs. Suppose someone told us the pair: 2 has the odd count and 3 the even one.

Read the string once and note, at every cut, how many 2s and 3s came before it. These are prefix counts. Call 2s minus 3s the **lead**. The gap of a piece is then one subtraction: the lead at its end minus the lead at its start.

Now fix the end. Its lead is fixed too, so the best start is the one with the lowest lead. But not every start is allowed:

- **The count of 2s must be odd.** So the 2s before the start and before the end must differ: one even, one odd.
- **The count of 3s must be even.** So the 3s before the start and before the end must match: both even or both odd.
- **The piece needs `k` digits.** So the start is at least `k` cuts back.

Each cut has one of four kinds: 2s even or odd, 3s even or odd. An end needs a start of exactly one kind. So four numbers are enough, the lowest lead seen for each kind.

Move the end one cut at a time. First file the start that is now `k` back. Then look up the kind this end needs, and subtract.

The picture below runs one such sweep. Watch start 3. Its lead, -1, replaces the 1 from start 1, and that pays off when the piece ends at cut 6.

<figure data-figure="one-pair"></figure>

### Then every pair

That sweep is right for its pair, but the pair was a guess: the most common digit against the rarest one present. It finds 3, and the answer is 5: the whole string has five 2s and no 0, so 2 against 0 gives 5 - 0 = 5. An absent digit can be the best partner, and the counts of the whole string don't tell us which pair wins.

So run the same sweep for all 20 pairs. The picture below does it for the shorter `0124` with `k = 4`, where an absent digit wins again: every pair that passes has 3 as its even digit.

<figure data-figure="all-pairs"></figure>

### Why nothing is missed

Take two starts of the same kind. Every later end that can use one can use the other. The end's lead is the same for both, so the lower start always gives a gap at least as large. The higher one can be forgotten.

The best piece has some pair and some end. The sweep for that pair stops at that end and finds the lowest allowed start, so it finds that gap.

### Where it goes wrong

- **Keeping one lowest lead for all four kinds.** On `4444333` with `k = 6` that returns 4, but four is an even count. The answer is 3.
- **Filing each cut at once, not when it is `k` back.** On `00001` with `k = 5` that returns 3, from the short piece `000`. The answer is 1.
- **Skipping digits that never appear.** On `22222` that leaves no pair at all. The answer is 5.

### Cost

Each sweep does constant work at each cut, and there are 20 sweeps, so the time is O(n). The counts take five lists of `n + 1` numbers, so the space is O(n).
