## Pattern

Backtracking over only the choices that are free. The first two numbers are the starting pair. Try each one, and check everything after it with sums.

## Key insight

Once the first two numbers are chosen, their sum is the third, and every later number follows in the same way. So only the starting pair needs a search.

## Questions that lead there

1. Show `question`. How could you cut 36915 so that the rules hold?
2. How would you solve it with no cleverness at all? Show `every-cut`, then step through it.
3. What does one more digit do to the number of rows? What does that mean for 200 digits?
4. Show `next-number` at its start. What must come next, and where must we cut?
5. Step through the rest of `next-number`. How many of these cuts did we choose?
6. So what is left to search? Show `every-pair`, then step through it.
7. In the first pair, one sum fits. Why can't you return the chain there?
8. Which pieces does the leading-zero rule forbid? Show `whole-search`, then step through it.
9. How many digits can a number below 2^31 have? So how many starting pairs are there at most?
10. Which numbers need the limit check: the starting pair, the sums, or both?

## Traps

- **Reading 00 as a number.** Ask: "Is 00 allowed, or only 0?" Let them run `zero-in-middle`.
- **Not checking the sums against the limit.** Ask: "How large is the last number in this chain?" Let them run `over-limit-chain`.
- **Returning a chain that leaves digits over.** Ask: "Which digits has your chain not used?" Let them run `leftover-tail`.
- **Returning only two numbers.** A pair can use up every digit with no sum checked. Ask: "How many numbers does a chain need?" Let them run `nineteen-nine`.
- **Rejecting the number 0.** Ask: "Is 0 on its own allowed?" Let them run `four-zeros`.

## Prerequisites

- Reading part of a string as a number.
- Nested loops over two lengths.
- The range of a 32-bit integer, and when a sum needs 64 bits.
