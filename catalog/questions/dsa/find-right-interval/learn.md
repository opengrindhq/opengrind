## Pattern

For each item, find the nearest other item that comes after a given value. Sorting the candidates once makes every lookup a search.

## Key insight

The starts are all different, so they can be put in order once. Then each interval's answer is the first start in that order that is at or after its end, and a search finds it without looking at the rest.

## Questions that lead there

1. For one interval, how many other intervals might be its partner? How much work is it to check them all for every interval?
2. Among the starts that reach a given end, which one is the partner?
3. If the starts were in sorted order, where would the partner of a given end sit?
4. How do you keep track of the original index once the starts are reordered?
5. What should happen when no start reaches the end?

## Traps

- **Taking the first far-enough start.** Ask whether the first one in the input is always the nearest. Let them run `first-fit-trap`.
- **Requiring a strictly later start.** Ask whether an interval can be its own partner. Let them run `self-match`.
- **Reporting the sorted position.** Ask what the answer should refer to once the starts have been reordered. Let them run `shuffled-order`.

## Prerequisites

- Sorting by a key while keeping the original index.
- Binary search for the first value that is at least a target.
