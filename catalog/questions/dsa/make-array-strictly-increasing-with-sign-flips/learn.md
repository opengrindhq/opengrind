## Pattern

Dynamic programming along the array, with three possible endings at each index.

## Key insight

What can come next depends only on the value just before it. So for each of the three values, keep the fewest moves that end there, and drop nothing that can be reached.

## Questions that lead there

1. Show `question`. Which values can one index end on?
2. How would you find the answer with no cleverness at all? Show `every-array`, then step through it.
3. How many arrays is that for three indices? For twenty?
4. What if we go left to right and always take the cheapest value that fits? Show `stuck`, then step through it.
5. Where did that go wrong? Which first value would have left more room?
6. Could we have known that at the first index?
7. Say two arrays both end on the same value. Which one is worth keeping?
8. So what do we need to remember at each index? Show `keep-all` at its start.
9. Which earlier values may come before this one, and which of them do we use? Step through `keep-all`.
10. What does it mean when no earlier value is lower? What if that happens to all three?
11. Where is the answer when the last column is full?

## Traps

- **Taking the cheapest value at each index.** It returns -1 when an answer exists. Let them run `greedy-stall-trap`.
- **Letting equal values through.** Ask whether 0 then 0 is strictly increasing. Let them run `all-ones-four`, which should give -1.
- **Forgetting that an index may stay at 0.** Moving every index costs one move too many. Let them run `two-equal`.
- **Adding to the smallest count without checking that its value is lower.** Let them run `mixed-small`, where no array rises.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a best answer so far and updating it.
