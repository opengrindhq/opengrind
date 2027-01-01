## Pattern

Count subarrays by where they end, in a single pass that carries one count from value to value.

## Key insight

Every subarray has exactly one last value. If a value differs from the one before it, the alternating subarrays that ended there each grow by this value, and the value alone is new. So the count goes up by one. If the value repeats, only the value alone is left, so the count is 1. Adding the count at every position gives the answer.

## Questions that lead there

1. Show `question`. How many alternating subarrays does the list `1, 0, 1` hold? Can you name them all?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, how many walks read the last value? How bad is that for 100,000 values that alternate all the way?
4. Now pick one position and count only the alternating subarrays that end there. In the list `1, 0`, which ones end at the 0?
5. If a value differs from the one before it, what happens to the alternating subarrays that ended there?
6. What is left at a value that repeats the one before it? Why is that 1 and not 0?
7. So what do you need to carry from one value to the next? Show `by-last-value`, then step through it.
8. Why is no subarray missed or counted twice?
9. How large can the total get, and what type holds it?

## Traps

- **Going back to 0 on a repeat.** A single value is alternating, so the count goes back to 1. Let them run `restart-trap`: 0 on each repeat gives 4, and the answer is 6.
- **Adding only the length of each alternating stretch.** The subarrays that start later in the stretch are missed. Let them run `pair-different`: it gives 2, and the answer is 3.
- **Adding a stretch only when a repeat ends it.** The last stretch ends because the list does, so it is never added. Let them run `alternating-seven`: it gives 0, and the answer is 28.
- **Keeping the total in a 32-bit integer.** Let them run `large-alternating`, where the answer is 5,000,050,000.

## Prerequisites

- Walking a list with a loop and comparing each value with the one before it.
- Knowing that a 32-bit integer stops just above two billion.
