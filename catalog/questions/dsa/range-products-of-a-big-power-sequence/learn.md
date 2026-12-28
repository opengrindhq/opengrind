## Pattern

Prefix sums over a sequence too long to write, found by jumping over blocks of power-of-two size, from the biggest down.

## Key insight

Every entry is a power of two, so a product is a sum of exponents. In a block of numbers that share their high bits, each lower bit is set in exactly half, so a whole block is counted with one short sum.

## Questions that lead there

1. Show `question`. Which numbers do the four tinted entries come from?
2. How would you answer this query with no cleverness at all? Show `walk`, then step through it.
3. How long would that take for a query that ends at position 10^15?
4. What do all the entries have in common? What happens to their exponents when you multiply them?
5. If you knew the exponent sum of the first `n` entries for any `n`, how would you get a range? Show `range-sum`, one stage at a time.
6. Now look at whole blocks. Show the columns of `one-block`. In the numbers 0 to 3, how often is each row filled?
7. What changes for the numbers 4 to 7? Show the rest of `one-block`.
8. You want the first 7 entries. Which block would you pass first, and what then? Show `jump`, then step through it.
9. When no block fits any more, where are the missing entries?
10. How do you raise 2 to a huge exponent and keep only the remainder?

## Traps

- **Taking the largest power first.** Ask: "Which entry of the list of 3 comes first?" Let them run `block-split-trap`.
- **Stopping when no block fits.** The missing entries sit in the next number's list. Ask what is left over for position 7. Let them run `single-middle`.
- **Leaving out the end position.** The end is included, so its sum covers one entry more than its position says. Let them run `example-1`.
- **Forgetting the shared powers.** A block that starts at 4 has a 4 in every number. Ask which row is full. Let them run `pair-blocks`.
- **Taking the exponent modulo the query's number.** The remainder is taken of the product, not of its exponent. Let them run `wide-span`.
- **Exponent sums in 32 bits.** They get far too big for that. Let them run `near-limit`.

## Prerequisites

- Reading a number's bits.
- Prefix sums: a range as the difference of two sums.
- Raising a number to a power with repeated squaring.
