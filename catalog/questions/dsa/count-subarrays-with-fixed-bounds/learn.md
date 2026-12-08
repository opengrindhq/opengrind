## Pattern

Scan once and remember where the most recent events happened. Each position then tells you how many valid answers end there, without rechecking the runs before it.

## Key insight

A run ending here is valid when it has no value outside the bounds and it contains both bounds. Those two conditions fix one stretch of valid starts. Three remembered positions give that stretch in constant time, so one scan covers every run.

## Questions that lead there

1. Checking every run is O(n^2). What makes a run valid, and can you say it in terms of positions?
2. A value outside the bounds spoils every run that contains it. Which runs survive it?
3. For a run ending at a given position, where must its smallest value sit, and where must its largest sit?
4. How many starts fit between those limits? Can that number ever be negative?
5. What is the largest total this can reach, and how many bits does it need?

## Traps

- **Checking values but not bounds.** Ask: "Does a run need the value 2 to appear, or only values between 2 and 4?" Let them run `missing-bound`.
- **Negative counts.** Ask what happens when the last bound is before the last bad value. Let them run `bad-middle`.
- **Bounds in the wrong order.** Ask whether a list can have a smallest value above its largest. Let them run `inverted-bounds`.
- **Overflow.** Ask how many runs a list of 100,000 equal values has. Let them run `all-max`.

## Prerequisites

- Keeping the last position of something while scanning a list.
- Counting how many whole numbers lie in a range.
