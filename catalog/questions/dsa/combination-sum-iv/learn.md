## Pattern

Count the ways to build each smaller total, then reuse those counts for every larger total.

## Key insight

Every sequence that adds up to a total ends with one number, and the part before it is a shorter sequence. So the count for a total is the sum of the counts for the totals below it, one for each number. Working out each total once, from the bottom up, avoids repeating the same work.

## Questions that lead there

1. If you try every first number and recurse on what is left, how often does the same remaining total come up?
2. How many totals are there to work out, and how many numbers are there to try for each one?
3. What is the count for a total of zero, and why is it not zero?
4. If a sequence ends with a particular number, what does the rest of it add up to?
5. Does the order of the loops change what you count? What does each order count?

## Traps

- **Counting combinations.** Looping over the numbers on the outside counts each set once. Ask whether 1 + 2 and 2 + 1 are the same sequence here. Let them run `order-counts`.
- **Using each number once.** Ask whether a number can appear more than once in a sequence. Let them run `repeat-needed`.
- **The empty start.** Ask what the count for a total of zero should be. If it is zero, every answer is lost. Let them run `one-coin`.

## Prerequisites

- Recursion, and why repeated subproblems are costly.
- Arrays used as tables indexed by a number.
- Summing counts over a small set of choices.
