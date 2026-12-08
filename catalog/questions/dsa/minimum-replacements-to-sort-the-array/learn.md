## Pattern

Walk the array from one end, keeping one limit that the next element must fit under. Cut an element only as far as it needs to be cut.

## Key insight

An element that is already at most the limit stays whole. An element that is bigger must be cut into pieces that each fit under the limit. The fewest pieces cost the fewest operations, and cutting as evenly as possible keeps the smallest piece as large as possible. That smallest piece is the limit for the element on the other side.

## Questions that lead there

1. Walking left to right, what goes wrong when a number is bigger than the number after it?
2. Which direction gives each element one clear limit to fit under?
3. A number has to become several pieces, each at most the limit. What is the fewest number of pieces that can do that?
4. Once it is cut, which piece touches the element on the other side? Is a large or a small piece better there?
5. How many operations does one huge number cost when the limit is 1?

## Traps

- **Rounding the piece count down.** Ask: "Do all the pieces fit under the limit?" Let them run `floor-trap`.
- **Keeping the whole value as the limit.** Ask: "Which piece sits next to the element on the other side?" Let them run `keep-trap`.
- **Keeping the answer in 32 bits.** Ask how large the answer gets when several huge values each need almost a billion operations. Let them run `overflow-sum`.

## Prerequisites

- Integer division, and rounding up without floating point.
- A single pass over an array, in either direction.
