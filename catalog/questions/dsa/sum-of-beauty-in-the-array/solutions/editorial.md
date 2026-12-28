## Check each index against the whole array

A score of 1 is easy: look at the two neighbours. A score of 2 is harder, because it depends on every other value in the array.

The simplest way follows the rule word for word. For each index, check that every value before it is smaller. Then check that every value after it is larger. If either check fails, fall back to the two neighbours.

The picture below scores `[2, 5, 3, 4, 7, 9]`, the fourth example. The shaded level is as high as the bar being scored. For a 2, the blue bars must stay under it and the orange bars must rise above it. The grid keeps the values each index is checked against.

<figure data-figure="every-bar"></figure>

Every index is judged by the rule itself, so the answer is right. A check can stop at the first value that breaks the rule. But when the array only rises, nothing breaks it, and every index reads the whole array. With 100,000 values that is about 10 billion reads.

That is O(n²) time and O(1) extra space, which is too slow. The rows of the grid are almost the same, yet we read each one from scratch.

## Prefix maximum and suffix minimum

Look at the blue bars again. If a value beats the tallest of them, it beats them all. So we don't need every value before an index, only the largest one. In the same way, we need only the smallest value after it.

We can collect the first number for every index in one walk from the left. The variable `high` carries the largest value seen so far. At each index, write `high` down, then let it take in the value there.

<figure data-figure="walk-right"></figure>

The order of those two steps matters. If `high` took in the value first, the value would be compared with itself. It could never be strictly greater, and no index would ever score 2. On `[1, 2, 3]` that mistake returns 1, but the answer is 2.

A second walk, from the right, does the same for the values after each index. Here `low` carries the smallest value so far.

<figure data-figure="walk-left"></figure>

These two rows have names. The largest value up to a point is a prefix maximum, and the smallest value from a point to the end is a suffix minimum.

Now each score needs only its own column. Watch index 4: its column climbs from 5 to 7 to 9, so it scores 2. At index 3 the 4 is not above the 5, so the neighbours decide.

<figure data-figure="step-up"></figure>

### Why it is correct

A value is greater than everything before it exactly when it is greater than the largest value before it. It is less than everything after it exactly when it is less than the smallest value after it. So the two comparisons give the same verdict as the full check. The neighbour rule is tried only when they fail, so no index scores twice.

Ties need strict comparisons. In `[1, 2, 2, 3]`, neither 2 beats the other, so the answer is 0. With `<=` in place of `<`, both would score 2 and the total would be 4.

### Cost

There are three walks over the array: two to fill the rows and one to score. Each does constant work at an index, so this is O(n) time. The two rows hold `n` numbers each, so it takes O(n) extra space.
