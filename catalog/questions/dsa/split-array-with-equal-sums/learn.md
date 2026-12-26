## Pattern

Fix the middle of three choices, so that the two sides can be worked out alone. Prefix sums give each piece's sum, and a hash set carries what the left side found to the right side.

## Key insight

Once the middle divider is fixed, the left divider affects only the first two pieces, and the right divider only the last two. Each left divider with two equal pieces gives a target. The right side then needs two pieces that both sum to a target.

## Questions that lead there

1. Show `question`. Which values belong to a piece, and which belong to none?
2. How would you check one choice of dividers? Show `one-choice`, then step through it. Why isn't it enough that three pieces match?
3. How can you get the sum of any piece without adding its values again? Show `add-once`, then step through it.
4. About how many choices of three dividers are there in 1,000 values?
5. Fix the middle divider. Which pieces does the left divider change? Which does the right one change?
6. When is a left divider worth keeping, and what do you need to remember about it? Show `left-side`, then step through it.
7. What two things must a right divider pass? Show `right-side`, then step through it.
8. Would it do to match the first piece with the fourth and the second with the third? Show `matched-pairs`, then step through it.
9. Suppose some choice of dividers works. Why must we find it?
10. How far from each end must the middle divider stay?

## Traps

- **Counting a divider in a piece.** Ask: "Which values are never added?" Let them run `seven-threes`.
- **Matching the pieces in pairs.** Ask: "First equals fourth, and second equals third. Is that enough?" Let them run `pairs-only-trap`.
- **Forgetting the fourth piece.** Ask: "The third piece reaches a target. Are you done?" Let them run `example-3`.
- **Letting a piece be empty.** Ask: "What is the shortest list that can work?" Let them run `six-zeros`.
- **Never looking at the targets.** Ask: "The right pieces match each other. Do they match the left ones?" Let them run `random-ten`.

## Prerequisites

- Prefix sums: running totals that give the sum of any piece with one subtraction.
- A hash set: it says whether it holds a value in one step on average.
