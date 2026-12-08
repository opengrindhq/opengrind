## Pattern

Count pieces of a sequence that satisfy a rule, where a long piece that satisfies the rule also contains many shorter ones that do.

## Key insight

Inside one run of equal gaps, a run of `k` values holds `(k - 2)(k - 1) / 2` arithmetic parts. Each new value that extends the run adds one more part for every part that ends just before it, so the count can grow by a running total. When the gap changes, the run breaks and the count starts again from zero.

## Questions that lead there

1. What is the smallest arithmetic part, and how many values does it have?
2. In a run of equal gaps, how many parts end at its third value? At its fourth?
3. When a new value extends the run, how many parts gain it as their last value?
4. What happens to that count when the gap changes?
5. Can you keep one running count and one total, without checking every subarray?

## Traps

- **Counting each run once.** Ask: "In `2, 4, 6, 8, 10`, how many arithmetic parts are there?" Let them run `long-run`.
- **Never resetting the count.** Let them run `gap-changes` to see a count that keeps growing after the gap changes.
- **Short arrays.** A single value and two values have no parts. Let them run `single-value` and `two-values`.
- **Repeated values.** Equal values have a gap of zero, which still counts. Let them run `all-equal-triple`.

## Prerequisites

- Subarrays as contiguous pieces of an array.
- A running total that you update as you move along the array.
- Thinking about how a count changes when a run grows by one.
