## Pattern

One pass from left to right that builds pairs and settles each number for good. Each choice is the best one right now, so this is a greedy scan.

## Key insight

End each pair at the first number that differs from its first one. No pair can end sooner, and ending later only leaves fewer numbers for later pairs.

## Questions that lead there

1. Show `question`. Which pair is wrong here, and why?
2. If you delete the first number, what happens to all the pairs after it?
3. How many sets of deletions are there to try for a list of 40 numbers?
4. Think about what is kept instead. The first pair starts with 8, and the next number is 8 too. Can both stay in this pair? Show `earliest-finish` up to the list.
5. Which is the first number that could end this pair? Show the next stage.
6. What if we wait and end the pair one number later? What is left for the other pairs? Show the last stage.
7. So what do you do with a number when nothing is waiting for a partner? And when something is? Show `fill-pairs`, then step through it.
8. The two 3s are neighbours and equal. Why do both stay?
9. What is left over at the end, and what must happen to it?
10. What do you need to remember between two numbers? Do you need the whole kept list?
11. What goes wrong if you delete from every two equal neighbours? Show `equal-neighbours`, then step through it.

## Traps

- **Deleting from every two equal neighbours.** Ask: "Are these two in the same pair?" Let them run `straddle-pair`.
- **Checking the pairs of the original list.** A deletion shifts everything after it. Ask: "After you delete the first 5, what are the pairs now?" Let them run `pairs-of-pairs`.
- **Starting a fresh pair after a deletion.** The old first number is still waiting for its partner. This also fails `pairs-of-pairs`.
- **Forgetting the number left waiting at the end.** Ask: "Is the length even now?" Let them run `example-3`, or `lone-zero` for the smallest case.

## Prerequisites

- Reading a list once while keeping a few variables up to date.
- Telling an odd count from an even one with the remainder after dividing by 2.
