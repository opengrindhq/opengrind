## Pattern

Narrow a range by comparing the sums of two equal parts, and keep the part that must hold the answer.

## Key insight

Exactly one value is larger, so the half that contains it always has the bigger sum. A single comparison therefore rules out half of the array. When the length is odd, the leftover middle position needs its own check, because it has no partner on either side.

## Questions that lead there

1. If you compare the sums of the two halves, what can you say about the half that holds the larger value?
2. Which half can you throw away after one comparison?
3. What happens to the leftover middle position when the length is odd?
4. How many comparisons does it take to shrink the range to a single position?

## Traps

- **Scanning position by position.** Ask how many comparisons a scan needs for 28 values. Let them run `long-run-ones`.
- **Counting the middle twice.** Ask which positions the right half covers when the length is odd. Let them run `skip-trap`.
- **Forgetting the odd length.** Ask what happens to the middle value when the two sums are equal. Let them run `centre-spike`.

## Prerequisites

- Halving a range and keeping one half.
- Counting how many halvings reach a single item.
