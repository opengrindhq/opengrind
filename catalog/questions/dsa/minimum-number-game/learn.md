## Pattern

Repeatedly take the smallest remaining value in pairs. Order the work so the smallest values come out in a known order.

## Key insight

Sorting turns "the smallest number left" into "the next position". After the sort, each round uses the next two positions, so the whole game is a fixed pattern.

## Questions that lead there

1. In one round, which two numbers are taken, and in what order?
2. Which numbers does the first round take if the list is in order from smallest to largest?
3. What happens to the second round's picks, and how do they relate to the first?
4. How do you find the smallest number left without scanning every round?
5. Within a round, which number does the result put first?
6. What does the result look like for a list that is already sorted?

## Traps

- **Putting Alice's number first.** Ask: "In a round, whose number goes into arr first?" Let them run `pair-order`.
- **Returning the sorted list.** Ask whether the order inside a round matters. Let them run `rising-run`.

## Prerequisites

- Sorting a list and reading it by position.
- Stepping through a list two at a time.
