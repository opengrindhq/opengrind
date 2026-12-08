## Pattern

Measure two one-sided runs at every element, then join them at the top.

## Key insight

Every bitonic sequence has one top element. The part before the top only climbs, so it is a rising run ending there. The part after it only falls, so it is a falling run starting there. Each side can be measured on its own, and the top is counted in both, so subtract one.

## Questions that lead there

1. Pick one element to be the top. What must be true of the elements before it?
2. Does the sequence have to rise at all? Could it only fall?
3. For one element, how long a rising run can end there? How long a falling run can start there?
4. If you add those two numbers, what have you counted twice?
5. Can you measure every element's two runs without rechecking the whole array each time?

## Traps

- **Only the rising side.** Ask: "Is a sequence that only falls bitonic?" Let them run `falling-run`.
- **Equal neighbours.** Ask whether two equal values can both sit in a strictly rising part. Let them run `dup-peak`.
- **Counting the top twice.** Ask what the top element contributes to each side. Let them run `two-rising`.

## Prerequisites

- Arrays and nested loops.
- Subsequences, and why they need not be next to each other.
- Dynamic programming on one dimension.
