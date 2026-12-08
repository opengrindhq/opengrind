## Pattern

Counting subsequences under a cap on their product, where the product only grows as values are added.

## Key insight

Every value is at least 1, so a product only grows as numbers join it. Anything above the limit can be dropped for good. Keep a count of subsequences for each product value up to the limit. Each number either joins the subsequences that already exist or it doesn't.

## Questions that lead there

1. How many subsequences does a list of 1000 values have?
2. When a new number joins a subsequence, what happens to its product?
3. Can a product above the limit ever come back under it?
4. So what is the smallest record you need while reading the values one at a time?
5. If you update that record in one direction, can the same number be used twice? Which direction avoids that?

## Traps

- **Dropping repeated values.** Two equal values at different positions are two different choices. Let them run `repeated-pair`.
- **Treating the limit as strict.** The product may equal the limit. Let them run `exact-bound`.
- **Counting the empty subsequence.** The statement asks for non-empty ones. Let them run `single-over`.
- **Forgetting the modulus.** Thirty ones already give more subsequences than the modulus. Let them run `ones-modulo`.

## Prerequisites

- Subsets and subsequences.
- Counting with a table indexed by value.
- Modular arithmetic.
