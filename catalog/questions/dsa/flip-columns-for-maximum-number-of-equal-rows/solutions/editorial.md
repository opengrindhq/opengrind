## Try every set of flipped columns

There are 2^n sets of columns to flip. For each set, count the rows that are all 0s or all 1s after the flips, and keep the largest count. This is always right, but with up to 300 columns the number of sets is astronomical: O(2^n · m · n) time.

## Compare every pair of rows

Two rows can be constant under the same flips exactly when they agree after each is measured against its own first cell. That is, the cells of one row, each XORed with that row's first cell, match the other row's cells XORed with its first cell. For each row, count the rows that agree with it this way and keep the best count. Checking every pair takes O(m² · n) time. That is correct, but it repeats the same comparison work for every pair, so it is a step toward the labelling idea below.

## Count rows by their label

Use the same comparison, but as a lookup. Give each row a label: its cells, each XORed with the row's first cell. Two rows get the same label exactly when they can be made constant together. So count the rows per label and keep the largest count. Each row is read once, so this is O(m · n) time and O(m · n) space.

Walk through `[[1, 1, 0], [0, 0, 1], [1, 0, 0]]`:

- Row 0 `1 1 0` has first cell 1, so its label is `0 0 1`.
- Row 1 `0 0 1` has first cell 0, so its label is `0 0 1`.
- Row 2 `1 0 0` has first cell 1, so its label is `0 1 1`.

The label `0 0 1` appears twice and `0 1 1` once, so the answer is 2. Flipping the first two columns makes rows 0 and 1 constant.
