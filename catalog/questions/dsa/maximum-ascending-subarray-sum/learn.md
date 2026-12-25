## Pattern

A single pass that carries one total: it grows while the values rise, and starts again at the value that breaks the rise.

## Key insight

No rising stretch can hold both sides of a break. Between breaks every value is positive, so starting earlier always totals more. That leaves one stretch for each end, and its total comes from the total just before.

## Questions that lead there

1. Show `question`. Where does each rising stretch have to stop, and why there?
2. How would you find the largest total with no cleverness at all? Show `every-stretch`, then step through it.
3. For 100 values that all rise, are the same values added up more than once?
4. A value is not greater than the one before it. Which stretches does that rule out?
5. The 9 is greater than the 4. Can a stretch that starts at the 9 ever beat the same stretch with the 4 in front? What fact about the values makes that true?
6. So for each end, how many stretches are left?
7. Say the total at the previous value is 13. What is the new total if this value is greater? What if it is not?
8. What do you need to remember, and what can you forget? Show `one-total`, then step through it.
9. What if equal values could join? Show `wrong-equal`, then step through it.
10. Does the longest stretch always have the largest total? Show `wrong-longest`, then step through it.

## Traps

- **Letting equal values join.** Ask whether two 10s can be in one strictly rising stretch. Let them run `equal-neighbours-trap`.
- **Starting the new total at zero.** Ask which stretch the value that broke this one belongs to. Let them run `restart-trap`.
- **Keeping the longest stretch.** Ask whether the most values always means the largest total. Let them run `longest-run-trap`.
- **Comparing only at a break.** Ask what happens when the best stretch reaches the end of the list. Let them run `best-at-end`.

## Prerequisites

- Looping over a list with an index.
- Contiguous subarrays, and what "strictly" means.
- Keeping the largest value seen so far.
