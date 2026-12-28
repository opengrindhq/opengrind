## Pattern

Greedy from the left: give each letter the smallest value the budget left allows, and never go back.

## Key insight

The first letter that differs decides the order, so earlier letters get the budget first. Each letter sits between two a's on the loop. If the nearer one is too far, going back by all the budget left gives the smallest letter in reach.

## Questions that lead there

1. Show `question`. How far is z from a on this loop?
2. How would you find the answer with no cleverness at all? How many strings is that for 100 letters?
3. You have two steps to spend on cab. Where would you spend them? Show `front-first`, then step through it.
4. So which letter should get the budget first, and why?
5. What is the best letter any position can hold? Show `two-ways` up to the letters. How many ways are there to reach it from y?
6. What does it cost to turn y into a?
7. With only one step, which letters can y become? Which is the smallest? Now show the last part.
8. What happens to the budget after that, and to the letters that follow?
9. Show `walk`, then step through it. Before each step, ask which way the letter will go, and how far.
10. Could any string within the budget have a smaller first letter than ours?

## Traps

- **Counting only the way back.** Ask: "How far is y from a if you go past z?" Show the picture straight, then let them run `wrap-to-a-single`.
- **Leaving a letter alone when a is too far.** Ask: "You have four steps left at j. Is there a smaller letter in reach?" Show the picture save, then let them run `back-round-and-short`.
- **Keeping the budget after moving a letter part of the way.** Ask: "How many steps did that letter just use?" Let them run `example-2`.
- **Spending from the last letter first.** Ask: "Which letter is compared first?" Let them run `wrap-run-three`.

## Prerequisites

- Letters as numbers: `a` is 0, `z` is 25.
- Dictionary order, and which position decides it.
