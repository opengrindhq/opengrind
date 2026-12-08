## Pattern

Walk left to right and keep the best result of the runs that end at the current value, in two forms at once.

## Key insight

A negative value flips the sign of a product. The most negative product ending at one position can become the most positive one after the next negative value. So keep both extremes at every step. The answer is the largest product you ever saw.

## Questions that lead there

1. What is the brute force, and how many subarrays does it check for 20,000 values?
2. For the runs that end at position i, how does a product change when a new value arrives?
3. Is the largest product ending at i always made from the largest product ending at i-1? What about a negative value?
4. What happens to a very negative product when the next value is also negative?
5. So what must you carry from one position to the next?
6. What does a zero do to what you carry?

## Traps

- **Keeping only the largest running product.** Ask what a negative value does to a small product. Let them run `flip-trap`.
- **Starting the best answer at zero.** Ask what the answer is for a list with one negative value. Let them run `lone-negative`.
- **Forgetting the current value alone.** Ask what a run starting fresh at a value after a zero should give. Let them run `zero-then-positive`.

## Prerequisites

- Signs of products: an even number of negatives gives a positive product.
- The difference between a subarray (consecutive values) and a subsequence (any picked values).
