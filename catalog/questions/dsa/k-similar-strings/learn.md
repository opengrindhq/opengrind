## Pattern

Breadth-first search over strings, one swap at a time, where each string only tries the swaps that can start a best plan.

## Key insight

The swaps of a best plan can be reordered so that the leftmost wrong position is fixed first, with a letter that is itself out of place. So at each string, only those few swaps need trying.

## Questions that lead there

1. Show `question`. Which positions are wrong, and how many of them can one swap fix?
2. Think of each string as a point and each swap as a line between two points. What is the question asking for now?
3. How would you find the fewest swaps with no cleverness at all? Show `every-swap`, then step through it.
4. How many strings did it reach for five letters? What happens with twenty?
5. Look at the leftmost wrong position. Must some swap bring the right letter there? Does it matter when?
6. Several later positions may hold that letter. What if we always take the first one? Show `first-match`, then step through it.
7. What did its first swap break? Which positions should we never take a letter from?
8. Two copies are still left. Can we tell which one is better? What do we do when we can't?
9. Show `leftmost`, then step through it. At each step, why is this position used, skipped or ruled out?
10. Two different first swaps can lead to the same string later. How do we avoid searching it twice?

## Traps

- **Halving the count of wrong positions.** Ask: "Can three letters that each need to move be fixed in pairs?" Let them run `trap-halve`: halving gives 1, and the answer is 2.
- **Taking a letter that is already right.** Ask: "Was that letter wrong where it was?" Let them run `trap-first-fit`: it gives 2, and the answer is 1.
- **Taking the first wrong copy and never trying the others.** Ask: "What does the other copy lead to?" Let them run `example-4`: it gives 3, and the answer is 2.
- **Forgetting the strings already reached.** The answer stays right, but the same strings are searched again and again. On `max-rotation` that makes more than 1.2 million entries instead of 13,120.

## Prerequisites

- Breadth-first search, and why it finds the fewest steps.
- A set of strings, to skip those already reached.
- Swapping two letters of a string by position.
