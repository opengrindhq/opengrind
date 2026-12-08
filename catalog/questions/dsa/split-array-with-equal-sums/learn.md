## Pattern

Fix the middle removed position, then check the two sides with running sums and a set.

## Key insight

Once the middle removed position is fixed, the left side and the right side can be checked separately. Every left choice that works leaves one target sum. The right side then needs a piece that hits that same target and a last piece with the same sum.

## Questions that lead there

1. How many ways are there to choose three removed positions in 1,000 values?
2. If the middle removed position is fixed, what does the left side need?
3. Can the left side's target be known without looking at the right side?
4. Once you have the targets, what must the right side match?
5. How can you check a piece's sum in constant time?

## Traps

- **Keeping the removed values in a piece.** Ask: which elements belong to a piece, and which are removed? Let them run `seven-threes`.
- **Checking only matching pairs.** Ask: do all four sums have to be equal, or only two? Let them run `pairs-only-trap`.

## Prerequisites

- Prefix sums: a running total lets you read any piece's sum in constant time.
- Sets for fast lookup of values seen earlier.
