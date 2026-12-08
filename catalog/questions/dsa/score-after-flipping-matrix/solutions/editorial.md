## Try every set of flips

Each row can be flipped or left alone, and so can each column. That gives 2 to the power of (m + n) choices, and each choice can be scored in m times n steps. This is correct and simple, but a 20 by 20 grid has about a trillion choices: O(2^(m+n) · m · n) time, O(1) extra space.

## Fix the first column, then take each column's majority

Look at the first column. It is worth more than all the other columns together, so settle it first: flip every row that starts with 0. Now every row starts with 1.

Each later column is independent from here. Flipping a column changes only its own values. So count its ones, and flip the whole column when that leaves more ones. Add up each column's ones, each weighted by its place value.

Walk through `[[1, 0, 1], [0, 1, 0]]`:

- Row 2 starts with 0, so flip it. The rows become `101` and `101`.
- Column 1 has 0 ones out of 2, so flip it. The rows become `111` and `111`.
- Columns 0 and 2 already have 2 ones each, so they stay as they are.
- The score is 7 + 7 = 14.

Each cell is looked at a fixed number of times, so the work is O(m · n) time and O(1) extra space.
