## Pattern

Greedy with a min-heap: join the two smallest items, put the result back, and repeat.

## Key insight

A stick is paid for in every join above it. So the two shortest sticks should be the ones at the bottom, under the most joins.

## Questions that lead there

1. Show `question`. How many joins do five sticks need? Can any order change that number?
2. So what can the order change? Show `paid-again`, then step through it. How many times was the 8 paid for?
3. Which sticks would you rather pay for many times?
4. Show the first tree of `swap`. Which two sticks are under the most joins?
5. Trade the 8 with the shortest stick. Can any join get dearer? Now show the second tree.
6. What does that say about the first join? And once it is done, what question is left?
7. How would you find the two shortest with no cleverness? Show `sort-again`, then step through it.
8. How much of the pile changed between two rounds?
9. What would hand you the shortest stick and take in a new one, both quickly? Show `shortest-on-top`, then step through it.
10. At the third join, why does the 11 wait?

## Traps

- **Joining in the order given.** Ask: "How many times do you pay for the first stick?" Let them run `trap-in-order`.
- **Joining the two longest.** Ask what the long sticks cost in later joins. Let them run `trap-biggest-first`.
- **Sorting once and joining from left to right.** Ask whether the joined stick is still one of the two shortest. Let them run `example-4`.
- **Forgetting to put the joined stick back.** Ask what is in the pile after a join. Let them run `typical-seven`.

## Prerequisites

- Heaps, and what a min-heap gives you.
- Saying why a greedy choice is safe, at least informally.
