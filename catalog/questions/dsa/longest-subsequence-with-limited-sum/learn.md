## Pattern

Sort, take the smallest first, and add up once. Then use binary search on the totals for each limit.

## Key insight

The `k` smallest numbers have the least sum any `k` numbers can have. So `k` numbers fit under a limit exactly when that sum fits. These sums only grow with `k`, and they are the same for every limit.

## Questions that lead there

1. Show `question`. For limit 7, which numbers would you keep? Must they be side by side?
2. Does the order of the numbers change their sum? So does it matter for this question?
3. You want to keep as many as you can under a limit. Which number would you take first, and why?
4. When should you stop? Show `smallest-first`, then step through it.
5. What did we add up again for the third limit that we had already added for the first?
6. What is the least that 3 numbers can add up to? Do you need a limit to answer that? Show `least-totals`, then step through it.
7. Given a limit, how do you read the answer from the totals?
8. The 4 smallest numbers go over the limit. What do you know about 5 numbers, or 6?
9. Which total should we test first? Show `search`, then step through it.
10. In that picture, limit 1 fits nothing. Where do lo and hi meet, and what length is that?

## Traps

- **Taking numbers in the order given.** Ask: "Must you keep the first number?" Let them run `subsequence-order-trap`.
- **Leaving out an exact sum.** Ask what should happen when the sum equals the limit. Let them run `strict-less-trap`.
- **Keeping only neighbours.** Ask whether a subsequence can skip a number in the middle. Let them run `typical-mix`.
- **Starting lo at 1.** Ask what the answer is when even the smallest number is over the limit. Let them run `no-answer`.
- **Returning the index of the last total that fits.** Ask how many numbers the total at index 0 adds up. Let them run `example-1`.

## Prerequisites

- Sorting a list, and what it costs.
- Running totals: each one is the total before it plus one more number.
- A loop that ends when two positions meet.
