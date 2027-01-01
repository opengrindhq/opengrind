## Pattern

Counting by splitting each array into two separate choices, with dynamic programming over multiples for the first and a binomial for the second.

## Key insight

An ideal array is fixed by two things: its different values in order, and the gaps where it rises. Each rise at least doubles the value, so there are at most 13 rises, however long the array is.

## Questions that lead there

1. Show `question`. If one value is 2, which values can come next? Does it matter what came before the 2?
2. So what would you keep for the arrays of one length, to count the arrays one place longer? Show `one-longer`, then step through it.
3. How much work is that for 10,000 places and 10,000 values? What happens at most of those places?
4. Starting from 1, how many times can the value rise before it passes 10,000?
5. Say an array uses exactly the values 1, 2 and 4, in five places. What is still left to decide? Show `rise-gaps` at the chain, then the arrays.
6. How many arrays does one chain with `k` rises make in `n` places?
7. Now we need the number of chains with `k` rises. What changes from the first approach? Show `one-more-rise`, then step through it.
8. How do the two counts go together? Show `add-up`, then step through it.
9. Why is no array counted twice?

## Traps

- **Counting a repeat as a rise.** Starting the multiples at the value itself lets a chain repeat it, and constant arrays are counted again. Ask: "Is going from 2 to 2 a rise?" Let them run `example-1`.
- **Choosing among the places, not the gaps.** Rises happen between neighbours. Ask how many gaps five places have. Let them run `two-values-only`.
- **Stopping at ten different values.** Ask how many values the array 1, 2, 4 and on to 1024 uses. Let them run `long-climb`.
- **Leaving out the last round.** The number of rises runs from 0 up to and including the most that fit. Ask which arrays have no rise at all. Let them run `example-3`.

## Prerequisites

- Looping over the multiples of a number.
- Dynamic programming with one count for each value.
- Binomial coefficients: the ways to pick `k` things out of `n`.
