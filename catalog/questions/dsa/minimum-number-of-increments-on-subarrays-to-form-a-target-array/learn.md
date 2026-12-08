## Pattern

Counting the fewest range updates that build a target array from zeros, where each update adds one to a contiguous stretch.

## Key insight

Go from left to right and remember the previous value. Only a value taller than the one before it needs new work, and that work is exactly the extra height. A value that drops is already covered by an operation that started earlier, so it costs nothing. The answer is the total of all the climbs, where the first value climbs from zero.

## Questions that lead there

1. If you had to build one position up to 4, how many operations would it take, and what would each one cover?
2. Now two neighbours, both 4. Can one operation serve both of them? What about 4 and 6?
3. Take 3 followed by 8. Could some of the operations that build the 8 also cover the 3? How many would be left over for the 8 alone?
4. When the next value is smaller, does it need operations of its own, or is it already covered by something that started earlier?
5. Compare each value with the one before it. What does the extra height over the previous value cost?
6. Add those costs over the whole array, starting from zero. What should a drop contribute?

## Traps

- **Counting climbs, not heights.** The candidate counts one operation per climb. Ask: if the 8 sits right after the 3, how many separate operations does the 8 need beyond the 3? Let them run `tall-jump`.
- **Keeping the drops.** The candidate adds every difference, drops included. Ask: what should a drop from 4 to 1 do to the total? Let them run `drop-then-rise`.
- **Forgetting the zero before the first value.** The candidate starts the previous value at the first element. Ask: where does the first position start before any operation? Let them run `one-unit`.

## Prerequisites

- Scanning an array once while keeping one saved value.
- Telling a count of events apart from a total of amounts.
- Why a range operation can end early, at an informal level.
