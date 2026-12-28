## Pattern

A greedy sweep from left to right, with a max-heap of right ends to pick from and a difference array to count what still covers each index.

## Key insight

When an index is short, some query that covers it has to be kept. The one that reaches furthest right covers everything the others cover from here on, so it is always a safe choice.

## Questions that lead there

1. Show `question`. How many kept queries does index 1 need over it? What if more than that cover it?
2. The task asks for the most queries to remove. What is that the same as asking about the ones we keep?
3. How would you do it with no cleverness? How many groups of queries is that for 20 queries?
4. Look only at index 0. Which queries could lower it? Show `safest-pick` with the three queries.
5. At index 0 itself, is any of the three better? Show the next stage. What is different after index 0?
6. Suppose a good answer keeps one of the shorter ones. What happens if you swap it for the longest? Show the last stages.
7. At a later index, which queries are you allowed to pick from? Show `sweep`, then step through it.
8. At index 2 the picture takes nothing, though more queries cover it than it needs. Why is that fine?
9. At index 4, how does the code know that two chosen queries have ended, without going back over them?
10. What gives you the furthest right end quickly, while new queries keep arriving?
11. What if the index is short, and every query left in the pool has already ended? Show `ended-query`.
12. Why not take the query that ends soonest and save the long one? Show `soonest-first`.

## Traps

- **Taking the query that ends soonest.** It sounds like saving the long one for later. Ask what the short one does for the next index. Let them run `earliest-end-trap`.
- **Forgetting that pooled queries end.** Ask: "You collected this query a while ago. Does it still cover this index?" Let them run `ended-in-pool`.
- **Ending the cover one index early.** A query still covers its own right end, so its cover stops one index later. Ask which index should stop counting it. Let them run `one-wide-cover`.
- **Returning the number of queries kept.** Ask what the question wants when every value is already zero. Let them run `single-zero`.

## Prerequisites

- Ranges with both ends included.
- Heaps (priority queues): push, look at the front, and pop.
- A running count that goes up when a range starts and down after it ends.
- Saying why a greedy choice is safe by swapping it into another answer.
