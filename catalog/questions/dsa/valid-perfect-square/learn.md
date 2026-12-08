## Pattern

Search over the possible answers, keeping a range that always contains the right one.

## Key insight

Squares grow steadily as the root grows. Testing one candidate tells you which way the answer lies, so the other half of the range can be thrown away.

## Questions that lead there

1. How big can the root of this number be? Could you test every candidate up to it?
2. If the square of a candidate is too small, which candidates can you rule out?
3. What is left after you test one candidate in the middle of the range?
4. How many tests do you need before the range is down to one candidate?
5. Which type holds the square of a root near the top of the range?

## Traps

- **Halving the number.** Half of the number is not a safe top for the root. Let them run `one`.
- **Stopping too early.** A rough cap on the root misses the largest square in range. Let them run `largest-square`.
- **Overflow.** A root near the top squares past 32 bits, so the square needs a bigger type. Let them run `largest-square` in a 32-bit language.

## Prerequisites

- Integer arithmetic and comparisons.
- Searching a sorted range by halving it.
