## Try every pair of positions

A value and its double can sit anywhere in the list, and either one can come first.

The simplest way is to try every pair. Take each position `i` and compare `arr[i]` with twice the value at every other position `j`. One match settles the answer.

The picture below walks the last example, `arr = [5, 4, 0, 6, 3]`. The grid beside the list has a cell for every pair. Each cell asks whether the row's value is twice the column's. Each step takes one value and works through its row.

<figure data-figure="every-pair"></figure>

It is correct, because every pair is compared until one matches. The dotted cells matter too. Zero is twice itself, so without the check that `i` and `j` differ, the single 0 would count as a pair.

Each comparison settles only one cell. With 500 values there are 249,500 of them, which is still fast enough here. This is O(n²) time and O(1) space, so a list 10 times longer takes about 100 times the work.

## Remember the values seen so far

Take one value, say 4. Only two values can pair with it: its double, 8, and its half, 2. So there is no need to compare 4 with everything before it. We only need to know whether an 8 or a 2 came by earlier.

A hash set answers that. It stores values, and tells you in about constant time whether one is in it.

Walk the list once. For each value `x`:

1. Ask the set for `2 * x`.
2. If `x` is even, ask for `x / 2` too.
3. If either is there, return true. If not, add `x` and move on.

The picture below runs this on the same list. Watch the grid: a value that finds nothing crosses out every pair it makes with an earlier value. Its column goes, where it would be the half, and so does its row, where it would be the double.

<figure data-figure="both-questions"></figure>

### Why it needs both questions

In that run the double came first: 6 was waiting when 3 arrived. The first example, `[7, 14, 2]`, has them the other way round. The next picture shows what happens when each value asks only for its double.

<figure data-figure="double-only"></figure>

By the time 14 arrives, 7 has already passed. So 14 must ask for its half.

<figure data-figure="half-first"></figure>

### Why nothing is missed

Every pair has an earlier value and a later one. When the later one asks, the earlier one is already in the set. It is either the double or the half of the later one, and we ask for both.

Two details keep false pairs out:

- **Ask first, then add.** On `[0, 7, 3]`, a set filled in advance would let the single 0 find itself.
- **Halve only even values.** In many languages, dividing the integer 3 by 2 gives 1. On `[1, 3]` that would find a pair that isn't there.

### Cost

Each value makes at most two lookups and joins the set at most once. Each takes constant time on average, so this is O(n) time. The set can grow to hold every value, so it is O(n) space.
