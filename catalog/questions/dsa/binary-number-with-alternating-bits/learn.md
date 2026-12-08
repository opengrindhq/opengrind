## Pattern

Check every neighbouring pair of bits at once, instead of one bit at a time.

## Key insight

Two neighbouring bits differ exactly when they XOR to one. Put the number against itself shifted by one place, and every neighbouring pair shows up as one bit of the result. The number alternates when that result is all ones.

## Questions that lead there

1. Which small numbers alternate, and what do they look like in binary?
2. What is the relationship between two neighbouring bits that differ?
3. If you line a number up with itself shifted one place, what does each position of the result tell you?
4. When would every position of that result be one?
5. How do you check that a number is all ones without a loop?

## Traps

- **Looking at the ends only.** Ask: "Do the two ends of a number tell you anything about the middle?" Let them run `trap-top-bottom`.
- **Looking at the lowest two bits.** Ask: "Does the top of the number take part in the answer?" Let them run `trap-low-two`.
- **Only banning two ones in a row.** Ask: "Is 1000 alternating?" Let them run `one-then-zeros`.

## Prerequisites

- Binary representation of integers.
- Bitwise XOR, shifts and AND.
