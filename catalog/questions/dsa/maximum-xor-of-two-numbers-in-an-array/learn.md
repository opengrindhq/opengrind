## Pattern

Build a number one bit at a time, from the top, and test each bit with a set of shortened values.

## Key insight

Two numbers' XOR, shifted right, equals the XOR of their shifted values. So at each bit you can ask, with a set lookup, whether a pair can produce the answer so far with one more bit set. Choices made for higher bits never need to change.

## Questions that lead there

1. Checking every pair is correct. Roughly how many pairs is that for 200,000 numbers?
2. Which is the highest bit that any number in the list has? Could the answer use that bit?
3. If you shift every number right by a few bits, what does the XOR of two shifted numbers tell you?
4. Given the top bits you have already chosen, how can you test whether the next bit can be set?

## Traps

- **Comparing each number with its neighbours after sorting.** Ask whether the best partner is always the nearest value. Let them run `sorted-neighbours-trap`.
- **Starting one bit too low.** Ask which bit is the highest one a number can use. Let them run `top-bit-pair`.

## Prerequisites

- Bitwise XOR, shifts and masks.
- Sets and fast membership lookup.
- The idea that a choice made from the top bit down can be kept without revisiting it.
