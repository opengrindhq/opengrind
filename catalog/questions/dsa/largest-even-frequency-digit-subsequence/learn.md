## Pattern

A greedy build, place by place: fix what the answer must contain, then give each place the largest digit that can still be finished.

## Key insight

No valid number starts with 0, so a longer one is always larger. Find the greatest length first. That also fixes how many copies of each digit are needed. Then take the largest digit for each place, as long as the rest still holds every copy needed.

## Questions that lead there

1. Show `question`. How many copies of each digit could a valid number keep here?
2. Should you take the largest digit you can, every time? Show `largest-each-time`, then step through it.
3. Two numbers don't start with 0. One has six digits and one has four. Which is larger?
4. If you choose a first digit, which digits can you no longer use? Which copy of it should you start at?
5. Is the largest digit always the best first digit? Show `first-digit`, then step through it.
6. One copy of the first digit is taken. How many more of it must follow, an odd or an even number? What about the other digits?
7. You know how many copies of each digit you need. What is left to decide?
8. What do you have to check before you take a digit? Show `fill` up to the second place, then ask: can the next 7 be taken?
9. Step through the rest of `fill`. Why can't a smaller digit at one place be made up for later?
10. How many digits do you try for each place, and what does one try cost?

## Traps

- **Taking the largest digit each time.** Ask: "Is a four-digit number ever larger than a six-digit one?" Let them run `threes-and-ones`.
- **Always starting with the largest digit.** Ask: "What do you lose when the first digit stands near the end?" Let them run `ones-twos`.
- **Letting 0 come first.** Ask: "Can the answer be 00?" Let them run `two-zeros`.
- **Counting the first digit like the others.** One copy is already taken, so an odd number must follow. Let them run `example-1`.
- **Starting with a digit that has no partner.** Ask: "Can the 9 stay if it is the only one?" Let them run `nine-then-zeros`.
- **Taking a digit without checking the rest.** Ask: "Are there enough copies after it?" Let them run `example-3`.

## Prerequisites

- Counting how often each digit appears, and odd and even numbers.
- Counts from each position to the end of a string, filled from right to left.
- Binary search in a sorted list of positions.
