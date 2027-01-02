## Pattern

Put the values in a hash set, then ask it once for each pair's sum.

## Key insight

A pair fixes the third value: it must be their sum. Every value is at least 1, so the sum is larger than both numbers added. If the list holds it, it is at a third position.

## Questions that lead there

1. Show `question`. Can you find two numbers here that add up to a third one?
2. How would you check every possibility with no cleverness at all? Show `every-triple`, then step through it.
3. How many reads could that take for 1,000 elements?
4. Add 3 and 8. If these are the two being added, what must the third value be?
5. Each scan asks whether the list holds a value. How could you answer that without reading the list again?
6. Show `where-the-sum-lands`, then step through it. Why does the brace always end to the right of both numbers?
7. So could the sum ever be one of the two numbers you added? Do you need to check its position?
8. When may you say true, and when may you say false? Show `all-pairs`, then step through it.
9. The set keeps one copy of each value. Why does `[6, 3, 3]` still give true?
10. Is it enough to test the largest value as the sum? Show `largest-only`, then step through it.

## Traps

- **Using one position twice.** Ask: "How many 2s are in the list?" Let them run `self-sum-trap`.
- **Testing only the largest value.** Ask: "Can a sum be smaller than some other value in the list?" Let them run `sum-not-largest`.
- **Looking for the sum only after the pair.** Ask: "Can the sum come before the numbers that make it?" Let them run `example-1`.
- **Dropping repeats before making pairs.** Ask: "What happens to the second 3?" Let them run `example-3`.

## Prerequisites

- Two loops that visit every pair of positions once.
- A hash set, and asking whether it holds a value.
