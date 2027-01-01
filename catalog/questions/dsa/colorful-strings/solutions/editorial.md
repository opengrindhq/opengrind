## Try every string

One string is easy to judge: count its letters and compare them with the three minimums. The hard part is how many strings there are. Each place has three choices, so `n` places make 3^n strings.

The simplest way is to try them all. Build each string, count its letters, and keep it if it has enough of each.

The picture below does this for the second example, `n = 4` with every minimum 1. It works through one first letter at a time. On the last step, look at the colours rather than the strings.

<figure data-figure="every-string"></figure>

It is correct, because every string is built and judged once. But 20 places make about 3.5 billion strings, and judging each one reads all 20 letters. The time is O(n · 3^n), and the space is O(n) for the string being judged.

## Split by the red and blue counts

The colours in that picture show the waste. `RRBG` and `GRBR` hold the same letters in a different order, so they always pass or fail together. Only the counts matter: how many `R`'s, `B`'s and `G`'s.

So don't build the strings. Go through the possible counts, and ask how many strings hold exactly those letters. Choosing two counts is enough. With `red` and `blue` fixed, `G` takes the other `n - red - blue` places.

### One split

How many strings of five letters have two `R`'s, one `B` and two `G`'s? The picture below first chooses places for the `R`'s, then for the `B`.

<figure data-figure="one-split"></figure>

The two `R`'s look the same, so we count pairs of places, not orders. The number of ways to choose `k` places out of `m` is called a binomial coefficient, written C(m, k). Here it is C(5, 2) × C(3, 1) = 10 × 3 = 30.

The second choice is out of 3, not 5, because the `R`'s already took two places. Choosing both from all `n` places lets an `R` and a `B` share a place. On the first example that gives 9, but the answer is 6.

### Every split

Now add up every split that keeps the minimums. The picture below does this for the fourth example, `n = 5` with every minimum 1. Each box is one split, and the one we just counted is on the line for 2 `R`'s, under 1 `B`. Watch where each line stops: one more `B` would leave no place for `G`.

<figure data-figure="splits"></figure>

The minimums set where both loops start and stop. `red` runs from `r` to `n - b - g`, which leaves room for the other two letters. `blue` runs from `b` to `n - red - g`, which leaves room for `G`.

### Why it is correct

A string has one `R` count and one `B` count, so it belongs to exactly one box. If it meets the minimums, the loops reach that box. Inside the box, the places of its `R`'s and `B`'s are one pair of choices. So every string is counted, and none is counted twice.

Three slips break it:

- **Forgetting `G` in the upper limit.** If `blue` runs up to `n - red`, strings with no `G` get in. The first example then gives 9.
- **Placing the minimums, then filling freely.** Put down one of each letter and let the spare place hold anything. `RRBG` is then counted twice, once for each `R` that could have gone first. The second example gives 72, but the answer is 36.
- **A total in 32 bits.** With `n = 20` and every minimum 1, the answer is 3483638676, which is too large for a 32-bit integer.

### Cost

There are at most about n²/2 splits, and each takes one multiplication. C(m, k) comes from a table of Pascal's triangle, where each entry is the sum of two above it. Python's `comb` works it out directly. So the time is O(n²), and the table takes O(n²) space.
