## Pattern

Sort once, then walk the list two positions at a time.

## Key insight

In sorted order, the smallest number left is always the next one in line. So each round uses the next two numbers. Alice's is the first and Bob's is the second, and they go into `arr` the other way round.

## Questions that lead there

1. Show `question`. In the first round, which number does Alice remove, and which does Bob remove?
2. Which of those two goes into `arr` first?
3. Play the second round by hand. What is `arr` now?
4. How did you find the smallest number each time? With 100 numbers, how much looking is that over the whole game?
5. What could you do once, before the first round, so that no pick needs a search?
6. Show `rounds`, then step through it. Why is the next number in line always the smallest one left?
7. In line, each round is blue then orange. Why is it orange then blue in `arr`?
8. Show `alice-first`, then step through it. Which part of the game did it get right, and which part wrong?
9. What if both numbers in a round are equal? Would you notice that mistake?

## Traps

- **Putting Alice's number in first.** Ask: "In a round, whose number goes into arr first?" Let them run `pair-order`.
- **Returning the sorted list.** Ask: "Is the order the numbers are removed the same as the order they go into arr?" Let them run `rising-run`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list two positions at a time.
