## Pattern

Count how often each part of the input shows up, then read off the part whose count breaks the pattern.

## Key insight

Adding the same value three times changes a count by three. So the count of anything that repeats in threes never changes its remainder after dividing by three. Only the single value can leave a remainder behind.

## Questions that lead there

1. If every value came three times, what would the sum of the list be? What would it be with one extra value?
2. Can you tell a value that appears once from the others without knowing which values there are?
3. Pick one bit position. How many values have a 1 there, and how much can a triple add to that count?
4. What is left of that count after you take it modulo three?
5. Do this for every position. How do you put the answer back together?

## Traps

- **Reusing the pairs trick.** Ask what XOR does to a value that appears three times. Let them run `xor-trap`.
- **Tracking a set of seen values.** Ask what happens to a value on its third appearance. Let them run `set-trap`.
- **Forgetting the sign.** Ask what the top bit means for a negative number. Let them run `negative-triple`.
- **Single element.** A list of one value is valid, and the answer is that value. Let them run `lone-value`.

## Prerequisites

- Arrays and a single pass over them.
- Binary digits and the bit operators for shifting and masking.
- Remainders, including the idea that repeated additions of a fixed number leave the same remainder.
