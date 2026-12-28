## Pattern

Binary search on the answer: total the list at one cap, and let that total rule out half of the caps. Then compare the cap found with the one just below it.

## Key insight

Raising the cap never lowers the total, so the totals pass the target once. Only the first cap to reach the target and the cap just below it can be closest.

## Questions that lead there

1. Show `question`. If we choose 5, what does each number become, and what is the new total?
2. What is the smallest value worth trying, and what is the largest? What happens above the largest number in the list?
3. How would you find the best value with no cleverness at all? Show `try-each`, then step through it.
4. What happens to the distance as the value rises? Why does it never shrink again once the total has passed the target?
5. How many additions is that for 10,000 numbers as large as 100,000?
6. Can a larger value ever give a smaller total? Show `crossing` up to the target band.
7. Which columns can still be closest? Ask why each of the others loses, then show the last stage.
8. If the middle value falls short of the target, which values can't be the first to reach it? Show `halve-values`, then step through it.
9. The search has found the first value that reaches the target. Is that the answer? Show `last-look`, then step through it.

## Traps

- **Returning the first cap that reaches the target.** Ask: "How far away is the cap just below it?" Let them run `tie-goes-down`.
- **Letting a tie go to the larger cap.** Comparing the two distances with "less than" keeps the wrong one. Let them run `tie-goes-down`.
- **Sharing the target evenly.** Ask: "If one number is too small to use its share, who makes up for it?" Dividing the target by the length gives 3 instead of 4. Let them run `unsorted-mix`.
- **Trying only the numbers in the list.** Ask: "Must the value be one of them?" Let them run `example-2`.
- **Searching up to the target.** Caps above the largest number all give the same total. Let them run `no-answer-cap`.
- **Forgetting that 0 is allowed.** Trying values from 1 up misses the smaller side of a tie. Let them run `zero-wins-tie`.

## Prerequisites

- Summing a list in one pass.
- Binary search for the first position where something becomes true.
- Absolute difference as a distance.
