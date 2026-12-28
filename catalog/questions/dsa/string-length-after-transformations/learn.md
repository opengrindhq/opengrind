## Pattern

Matrix exponentiation over letter counts: write one round of changes as a table, then double the table instead of repeating the round.

## Key insight

What a letter turns into depends only on that letter. So after half a block each letter is a handful of letters, and the table already says what each of those does in the other half.

## Questions that lead there

1. Show `question`. After one transformation, what does the string become, and how long is it?
2. Can we write the string out for a billion transformations? What do we have to return?
3. Does a letter ever care which letters are beside it? So what is enough to know about the string?
4. In one transformation, which letters make a b? Show `count-letters`, then step through it.
5. How many rows would that picture have for the largest `t`?
6. The rule is the same every time. Can we say what one z becomes after two transformations, using only what each letter becomes after one?
7. And after four, using what we know about two? Show `double-block`, then step through it.
8. Which of the blocks 1, 2, 4, 8 add up to 5? To any `t`?
9. We have a table for a block, and the string's counts. How do we get the counts after the block? Show `use-tables`, then step through it.
10. How many tables does a billion need?

## Traps

- **Stopping at z.** Ask: "What comes after z in this alphabet?" Let them run `wrap-trap-y`: without the wrap, one y gives 1 letter in place of 3.
- **Changing the counts while still reading them.** A letter that has just been made is then moved again in the same transformation. Let them run `example-4`: it gives 1536, not 12.
- **Growing each letter by its own number every time.** Ask what an a is after one transformation: it is no longer an a. Let them run `one-letter-spreads-wide`: 25 × 25 is 625, but the answer is 25.
- **Using every table on the string.** Only the blocks that add up to the number of transformations count. Let them run `example-2`: using the blocks of 1 and 2 makes three transformations and gives 16, not 8.
- **Repeating the round a billion times.** The counts are right but far too slow. Let them run `one-letter-billion-steps`.
- **Multiplying in 32 bits.** Two remainders below the modulus have a product near 10^18. Let them run `top-letters-max-rule` in a language with fixed-size integers.

## Prerequisites

- Counting letters in an array of 26.
- Wrapping an index around with a remainder.
- Taking a modulus after each addition and product.
- Writing a number as a sum of powers of two.
