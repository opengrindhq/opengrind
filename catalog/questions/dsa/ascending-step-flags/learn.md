## Pattern

One pass over an array, comparing each element with its neighbour on the left.

## Key insight

Each flag after the first needs only two numbers: the element and the one just before it. Both are already in the array, so one walk from the second element gives every flag.

## Questions that lead there

1. Show `question`. Why is the first flag already filled in?
2. What two numbers do you need for the flag at position 2?
3. Those two numbers sit at different positions. How could you put them in the same column? Show `line-up`, then step through it.
4. In that picture, why is the first box of the copy crossed out?
5. What should the flag be when the two numbers are equal?
6. Where else can you find every number in the copy?
7. So do you need the copy at all? Show `walk`, then step through it.
8. At which position does the loop start, and what would it read if it started at 0?
9. Show `first-only`, then step to the first red flag. Which element did that code read, and which should it read?
10. What does the code return for an array of one element?

## Traps

- **Comparing with the first element.** Ask: "Which element does the rule name?" Let them run `unsorted-typical`.
- **Counting equal as larger.** Using `>=` gives every repeated value a 1. Let them run `flat-zeros`.
- **Setting the first flag to 0.** The rule gives it a 1 even with nothing before it. Let them run `single-zero`.

## Prerequisites

- Arrays and positions that count from 0.
- A loop that can start at position 1.
