## Pattern

A ring of constraints where each value depends on two neighbours. Look for a quantity that cancels out around the ring.

## Key insight

Each bit of the original appears in exactly two entries of derived, once with each neighbour. Two copies of the same bit cancel under XOR. So the XOR of all the entries of derived must be 0, and any derived array with total 1 is impossible. When the total is 0, a valid original always exists.

## Questions that lead there

1. If you knew one bit of the original, could you find all the others? What would stop you?
2. When the chain comes back around to the first bit, what must be true?
3. How many times does each original bit appear in derived? What does XOR do to a bit that appears twice?
4. So what single number about derived decides the answer?
5. Could that number be computed in one pass without building any original?

## Traps

- **Forgetting the wrap-around.** Rebuilding the chain and never checking the last entry accepts too much. Let them run `odd-ones-trap`.
- **Counting the wrong bits.** The parity that matters is the count of ones, not zeros. Ask why the two only agree when the length is even. Let them run `odd-zeros-trap`.

## Prerequisites

- XOR: 1 when two bits differ, 0 when they match, and x XOR x is 0.
- Reading a ring of values with a wrap-around index.
- Checking a claim against a small case before trusting it.
