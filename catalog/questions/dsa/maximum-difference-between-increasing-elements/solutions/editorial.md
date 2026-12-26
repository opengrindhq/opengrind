## Check every pair

The smallest number may come after the largest one. So we can't just subtract one from the other.

The sure way is to try every pair. Take each index as the first of the pair, and every later index as the second. Keep the largest difference above zero. Start the best at -1, so that is what we return when no pair counts.

The picture below does this on the fourth example. The red line is the first number, and a later column's difference is the part above it. The grid has a cell for every pair: row is the first index, column the second. Each step fills one row.

<figure data-figure="all-pairs"></figure>

No pair is skipped, so it is correct. But 1,000 numbers make about 500,000 pairs. That is O(n²) time and O(1) space. It passes at this size, but a list ten times longer costs a hundred times more.

## One pass, keeping the smallest number so far

Turn the question around. Fix the second number, and ask which earlier number to pair it with. The picture below does this for one second number.

<figure data-figure="fixed-second"></figure>

Every choice is subtracted from the same number, so the smallest earlier one leaves the most. Each second number needs one thing from the past: the smallest number before it.

That is easy to keep up to date. Walk the list from the left with the smallest number so far in `min_val`. This is called a running minimum, or a prefix minimum. At each index there are two cases:

- The number is larger than `min_val`. Their difference is the best one that ends here, so compare it with `best`.
- The number is equal or smaller. Nothing before it is smaller, so no pair ends here. It becomes the new `min_val`.

The picture below runs this on the fourth example. The red line is `min_val`, and the blue band is the difference measured. Brute force filled all fifteen cells of the grid. Here only three are measured, and the rest are crossed out.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

A number stops being a possible first number only when one at least as small is there to replace it. A new low replaces everything before it, for all later pairs. A larger number never replaces the low we have. So the best partner for each second number is always the one we kept.

A new low must not touch `best`. On `[3, 15, 1]` the smallest number comes last, with nothing after it. The answer is 12, from the pair found before it.

### When no pair counts

If the numbers never rise, nothing is ever measured. The picture below walks the second example: every pair is crossed out, and `best` keeps its starting value.

<figure data-figure="only-falls"></figure>

That is why `best` starts at -1 and not 0. Equal numbers end the same way. On `[4, 4, 4]` no number is larger than `min_val`, so the answer is -1.

### Cost

Each number takes constant work, so this is O(n) time. Two numbers are kept, so it is O(1) space.
