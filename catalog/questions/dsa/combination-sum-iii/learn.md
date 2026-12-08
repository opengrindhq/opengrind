## Pattern

Choosing a fixed number of items from a small pool, with a running total to hit, and no item used twice.

## Key insight

If the digits in a set must increase, every set is built exactly once. Each partial set then has a known remaining total, and any path where the next digit is already too big can be dropped together with all its extensions.

## Questions that lead there

1. Does the order of the digits in a set matter? If not, how many times would each set appear if you tried every order?
2. What rule on the digits removes those repeats?
3. Once you have picked some digits, what do you still need to know to finish?
4. When the next digit is bigger than what remains, what can you say about every digit after it?
5. How do you know a set is complete?

## Traps

- **Letting a digit repeat.** Ask: "Can the next digit be the same as the one you just took?" Let them run `pair-of-four`.
- **Forgetting the size.** Ask whether a set of two digits can be an answer when k is three. Let them run `triples-sum-twelve`.
- **Stopping at eight.** Ask which digits the problem allows. Let them run `pair-of-seventeen`.

## Prerequisites

- Recursion, and what a call returns to its caller.
- Copying a list before saving it, so later changes do not alter the saved answer.
- Counting combinations in a small pool.
