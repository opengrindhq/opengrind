## Pattern

A choice made again and again over a shrinking basket, where the same smaller basket can come up many ways. Search the choices, and cache each basket's answer.

## Key insight

The cheapest way to finish a basket depends only on what is still needed. Two different routes that leave the same leftover basket have the same best finish, so the answer for each leftover basket is worked out once.

## Questions that lead there

1. What is the cheapest total if no bundle is used at all?
2. After you use a bundle, what is left to buy? Is that the same kind of problem?
3. How many different leftover baskets can there be?
4. What do you need to store, so a basket you have already finished is not finished again?
5. Can a bundle ever be used when it holds more than you need? What does the rule say?

## Traps

- **Taking the biggest saving.** Ask whether that bundle might use up pieces a pair of smaller bundles would cover for less. Let them run `trap-best-saving`.
- **Letting a bundle overbuy.** The customer never takes extra pieces. Let them run `trap-overbuy`.
- **Using each bundle once.** The statement lets a bundle be bought again and again. Let them run `trap-once-only`.
- **Forgetting to price the leftovers.** When no bundle fits, every piece is bought singly. Let them run `no-offer-fits`.

## Prerequisites

- Recursion over a choice, and what a base case is.
- Memoisation: caching a function's answer by its arguments.
- Tuples or strings as dictionary keys, since lists can't be keys in Python.
