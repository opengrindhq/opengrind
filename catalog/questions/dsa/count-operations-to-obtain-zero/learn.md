## Pattern

Repeated subtraction is division. When the same number is taken away over and over, count the whole run at once.

## Key insight

The smaller number stays the same until the larger one drops below it. So the operations in that run are the number of times it fits, and the next round starts with the smaller number and the remainder.

## Questions that lead there

1. Show `question`. For 7 and 2, what does the first operation do?
2. When do we stop, and what if a number is 0 at the start?
3. Show `one-at-a-time`, then step through it. Which number is cut in each of the first three operations, and by how much?
4. Why does the fourth operation cut the other number?
5. How many operations would 100,000 and 1 need?
6. Could you find the size of the first run without doing it?
7. What is left of the larger number after the run, and why must it be less than the smaller one?
8. Show `run-at-once`, then step through it. What does each round add to the count?
9. What if we added one for each round instead? Show `round-as-one`, and ask how many operations each bracket covers.
10. How small is the remainder, compared with the larger number? What does that say about the number of rounds?

## Traps

- **Counting a round as one operation.** Ask: "How many times is 1 taken from 10 before it reaches 0?" Let them run `one-remainder-trap`.
- **Stopping at equal numbers.** Ask: "Is either number 0 yet?" Let them run `equal-at-limit`: it needs one operation, not none.
- **Dividing by 0.** Ask what the first division would be when the second number starts at 0. Let them run `second-zero`.

## Prerequisites

- Whole-number division and the remainder.
- Loops that stop on a condition.
