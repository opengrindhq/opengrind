## Pattern

Search over strings one swap at a time, and keep the search small by only trying swaps that can help.

## Key insight

Look at the leftmost wrong position. A swap that puts the right letter there is the only kind of move that makes progress, and a swap with a position that is already right never helps. With that rule the search stays narrow.

## Questions that lead there

1. Count the wrong positions. If every swap fixed two of them, what would the answer be?
2. Can a swap fix only one wrong letter? Think of three letters that each need to move.
3. Take the leftmost wrong position. Which later positions could supply the letter it needs?
4. Should a swap ever move a letter out of a place where it is already right?
5. Many different swap orders reach the same string. How would you avoid counting that string twice?
6. Explore one swap deep, then two, and so on. What search does that remind you of?

## Traps

- **Halving the wrong positions.** Ask: "Can three letters that each need to move be fixed in pairs?" Let them run `trap-halve`.
- **Taking the first matching letter.** Ask: "Does your swap move a letter that was already right?" Let them run `trap-first-fit`.

## Prerequisites

- Breadth-first search, and why it finds the fewest steps.
- Sets of strings, to skip states already seen.
- Counting letters in a pair of strings.
