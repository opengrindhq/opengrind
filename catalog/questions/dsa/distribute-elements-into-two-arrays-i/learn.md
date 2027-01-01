## Pattern

Simulation: follow the rules step by step, and keep exactly what the next step needs to read.

## Key insight

Each placement looks only at the last element of each list, and adds only at an end. So two separate lists do every step without moving a number.

## Questions that lead there

1. Show `question`. Where do the first two numbers go, and is anything compared for them?
2. For the third number, 6, which two numbers does the rule compare? Is 6 one of them?
3. You must return one list. How could you build that list directly, with `second` behind `first`? Show `one-list`, then step through it.
4. Which step had to move numbers, and why did the others move none?
5. Where does each of the two lists grow? What does that suggest about how to store them?
6. Show `two-lists`, then step through it. Before each step, ask which list the number joins.
7. After 6 joins `second`, does 10 ever matter again before the lists are joined?
8. What would happen if you compared the first two numbers once and kept the result? Show `opening-trap`, then step through it.
9. How many times is each number placed, and how many times is it copied?

## Traps

- **Comparing the opening numbers every time.** Ask: "After 30 joins `first`, what is its last element?" Let them run `falling-run`.
- **Comparing the new number with an end.** The rule compares the two ends with each other. Let them run `example-2`: 9 is larger than 7 and still joins `first`.
- **Taking turns.** The lists don't alternate. Let them run `rising-run`, where every number after the first goes to `second`.
- **Comparing the largest of each list.** The last element is not always the largest. Let them run `falling-run`.
- **Leaving the split where it was after an insert.** This breaks the one-list version. Let them run `zigzag`.

## Prerequisites

- Reading the last element of a list and adding to its end.
- A single loop over a list, starting from its third element.
