## Pattern

Bit manipulation: compare every neighbouring pair of bits in one operation, instead of one pair at a time.

## Key insight

Shift the number right by one place, and each bit sits in the same column as its right neighbour. XOR then gives a 1 for each pair that differs. The first column always gives 1. So the number alternates exactly when the result, `x`, is all ones, and that is when `x & (x + 1)` is 0.

## Questions that lead there

1. Show `question`. Which pairs of bits do you have to compare, and how many of them may match?
2. How would you do it with the bits written as text? Show `pairs`, then step through it.
3. When can that walk stop early? Show `pairs-stop`, then step through it.
4. The walk takes a step for each pair, because the two bits sit side by side. Show `line-up` and stop at its first step. How could you put each bit in the same column as its neighbour?
5. Take the next step. Which operation gives a 1 where the two bits of a column differ?
6. Take the last step. Why does the first column always give 1, and what must the other columns give?
7. How can you tell that a number is all ones without a loop? Show `all-ones`, and ask what adding one will do before each step.
8. What if one pair matches? Show `zero-inside`. Where does the carry stop, and which bit does it never reach?

## Traps

- **Comparing only the two ends.** Ask: "Do the highest and lowest bits say anything about the pairs between them?" Let them run `trap-top-bottom`.
- **Comparing only the two lowest bits.** Ask: "Could a pair further left match?" Let them run `trap-low-two`.
- **Only looking for two ones side by side.** Ask: "Is 1000 alternating?" Let them run `one-then-zeros`.
- **Checking only that x is not zero.** Ask: "Can x ever be zero when n is at least 1?" Let them run `example-2`.

## Prerequisites

- Binary notation, highest bit first.
- Bitwise XOR, AND and the right shift.
- Adding one in binary, with a carry.
