## Pattern

Cut both strings into pieces, then compare how many copies of each piece they have.

## Key insight

The pieces may go in any order, so their places don't matter. Only the number of copies of each piece does. The answer is true exactly when both strings have the same pieces, each the same number of times.

## Questions that lead there

1. Show `question`. How long is each piece, and what are you allowed to change?
2. How would you answer this with no cleverness at all? Show `every-order`, then step through it.
3. How many orders are there for 3 pieces? For 10?
4. Cut `t` into pieces of the same length. Where must each piece of `t` come from?
5. Does it matter where that piece sat in `s`?
6. If `t` has the piece `ab` twice, what must `s` have?
7. So what would you write down while reading the pieces of `s`, and what would each piece of `t` do to it? Show `balance`, then step through it.
8. What does a count below zero say? What does one above zero say?
9. Could you skip the counts, and only check that each piece of `s` is somewhere in `t`? Show `any-copy`, then `short-of-copies`.

## Traps

- **Checking without counting.** Each piece of `s` appears in `t`, but not as many times. Let them run `shared-pieces`.
- **Cutting pieces of `k` letters.** `k` is the number of pieces, not their length. Let them run `example-1`, where three pieces have two letters each.
- **Moving letters inside a piece.** Treating `xy` and `yx` as the same piece says yes too often. Let them run `example-2`.
- **Comparing only the letters.** Both strings always use the same letters, so that check says yes every time. Let them run `whole-swap`, where the one piece can't change.

## Prerequisites

- Cutting a string into pieces of a fixed length.
- A hash map from a string to a count.
