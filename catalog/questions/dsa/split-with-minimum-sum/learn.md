## Pattern

Greedy: give the places that count the most to the smallest digits.

## Key insight

A digit's cost depends on its place. Keep the two lengths even, then fill the places from the biggest down, always with the smallest digit left.

## Questions that lead there

1. Show `question`. What are two different ways to split these digits?
2. Say one number must use the digits 7, 2 and 5. Which order makes it smallest?
3. How would you find the best split with no cleverness at all? Show `every-split`, then step through it.
4. Which rows have the large sums? What do their numbers have in common?
5. Say one number has three digits and the other has one. Where could the front digit move so that it counts less?
6. So five digits split three and two. How many times does each place count?
7. Which digit should take the hundreds place, and why? Show `deal`, then step through it.
8. Look at which number each digit joined. What short rule gives the same result?
9. What does a zero cost in a front place?

## Traps

- **Cutting the ordered digits in half.** One number gets all the large digits. Let them run `halves-trap`, then show the picture halves.
- **Dealing from the largest digit down.** The large digits land in the front places. Let them run `descending-digits`.
- **Dealing the digits in the order given.** They must be in increasing order first. Let them run `example-1`.
- **Dropping the zeros.** They cost nothing in front, so there is no need. Ask what is left for the second number in `two-digits-small`, where the digits are 1 and 0.

## Prerequisites

- Place value: what a digit is worth in the units, tens and hundreds.
- Sorting a few values.
