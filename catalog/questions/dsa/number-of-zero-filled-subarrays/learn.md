## Pattern

A single scan that keeps a running count: the streak of zeros ending at the number just read.

## Key insight

Count subarrays by where they end. The all-zero subarrays that end at a zero are exactly as many as the zeros in a row ending there. So each zero adds the current streak to the total.

## Questions that lead there

1. Show `question`. Which subarrays of this list hold only zeros? Can you name all four?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, which zeros get read more than once? How bad is that for 100,000 zeros?
4. Now pick one zero and count only the subarrays that end there. Where can they start?
5. If two all-zero subarrays end at one zero and the next number is also a zero, how many end at that one?
6. What happens to that count at a number that isn't zero?
7. So what do you need to remember from one number to the next? Show `streak-walk`, then step through it.
8. Why does no subarray get counted twice?
9. How big can the total get when all 100,000 numbers are zero?

## Traps

- **Counting only the zeros.** Longer subarrays count too. Let them run `two-zeros`, which has two zeros and three subarrays.
- **Adding a run only when it ends.** A run that reaches the end of the list is never added. Let them run `trailing-zeros-trap`.
- **Not setting the streak back to 0.** The second run carries on from the first. Let them run `separated-blocks`: it gives 15, and the answer is 9.
- **Treating negatives like zeros.** Testing for "zero or less" counts too many on `negative-with-zeros`.
- **A total that is too small a type.** In C++ or Java, a 32-bit total overflows on `large-all-zeros`.

## Prerequisites

- Arrays and a single pass over them.
- What a 32-bit integer can hold, and which type holds more.
