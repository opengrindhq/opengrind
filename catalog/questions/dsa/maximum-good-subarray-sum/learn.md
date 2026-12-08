## Pattern

Running totals and a lookup table: for each end, find the best earlier start that makes a good partner, using a map from value to the best start so far.

## Key insight

The total of a subarray is the running total at its end minus the running total just before its start. For a fixed end, a good start must hold a value exactly k away from the end's value. Among those starts, the one with the smallest running total before it gives the largest total. So the map only needs the smallest running total seen for each value.

## Questions that lead there

1. How is the total of a subarray related to two running totals?
2. For a fixed last element, which earlier elements can be the other end of a good subarray?
3. If two earlier elements have the same value, which one should you keep, and why?
4. Can you update that map as you go, so each element is visited once?
5. What should the answer be when every good total is negative?

## Traps

- **Keeping the first start for each value.** Ask: "Could a later start with the same value leave a bigger total?" Let them run `later-start-cheaper`.
- **Overwriting with the latest start.** Ask: "When a value repeats, is the newest start always the cheapest?" Let them run `many-good-ties`.
- **Checking only one side of the gap.** Ask: "Does the partner always have to be the smaller value?" Let them run `reversed-gap-trap`.
- **Starting the best total at zero.** Ask: "What should the answer be if every good subarray loses money?" Let them run `negative-best`.

## Prerequisites

- Running totals (prefix sums) over an array.
- Hash maps with lookups by key.
- Keeping a minimum while scanning.
