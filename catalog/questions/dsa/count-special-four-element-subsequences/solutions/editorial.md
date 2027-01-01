## Check every choice

The product rule ties all four picks together. So it looks as if we must hold all four indices at once to test it.

The simplest way does exactly that. Try every `p`, `q`, `r` and `s` that leave the gaps, compare the two products, and count the matches.

The picture below runs this on the last example, eight numbers long. The grid has one cell for each allowed choice. Its row gives `p` and `q`, and its column gives `r` and `s`.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. But an array of 1,000 numbers has about 41 billion allowed choices. That is O(n⁴) time and O(1) space, which is far too slow.

Look at the grid again. Its rows are left pairs and its columns are right pairs. We want to work on each side alone, and then combine them.

## Fix the middle pair and tally the left side

The rule is `nums[p] × nums[r] = nums[q] × nums[s]`. Every value is positive, so we can divide both sides by `nums[q] × nums[r]`:

`nums[p] ÷ nums[q] = nums[s] ÷ nums[r]`

Now the left side uses only `p` and `q`, and the right side only `r` and `s`. So we never need all four at once. A left pair and a right pair work together exactly when their quotients are equal.

So move `r` along the array and keep a hash map called the left tally. It stores each left quotient and how many pairs gave it. For each `r`, do three things:

1. Count the quotients `nums[s] ÷ nums[r]` for every `s` from `r + 2` on.
2. Look up each one in the left tally. Multiply the two counts, because every left pair goes with every right pair.
3. Add the pairs whose `q` is `r - 1`, ready for the next `r`.

Watch the small grid of counts below. When both rows have a count under the same quotient, one lookup settles several choices. Each step shows the left tally as this `r` uses it.

<figure data-figure="match-sides"></figure>

At `r = 4`, the quotient 0.5 was seen once on the left and twice on the right, which gives 2 choices. At `r = 5`, it is twice on the left and once on the right, which gives 2 more.

### Why nothing is missed

Every choice has exactly one `r`. When the loop reaches it, the tally holds every left pair whose `q` is at most `r - 2`, and no others. So each special choice is counted once, at its own `r`, and the gap rule always holds.

The order of the steps matters. If the pairs for `q = r - 1` joined before the lookup, `q` and `r` would be neighbours. On `all-equal-seven`, seven fives, that mistake returns 5. The answer is 1.

Dividing is safe here. Equal fractions always give the same double, such as 2 ÷ 4 and 4 ÷ 8. Two different fractions with parts up to 1,000 are too far apart to round to the same one. Whole-number division would break this, because it turns both 1 ÷ 2 and 1 ÷ 3 into 0.

### Cost

Each `r` looks at the indices after it once, and adds at most `n` left pairs. That is O(n) work for each of `n` values, so O(n²) time.

The left tally can hold hundreds of thousands of different quotients at the limits, so it takes O(n²) space. The answer can pass 40 billion, so the total needs a 64-bit integer.
