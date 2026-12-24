## Pattern

Dynamic programming sped up with a monotonic deque: each answer needs the largest of the last `k` answers, and the deque keeps that one at the front.

## Key insight

The best score at a position is its own number, plus the largest best score among the positions that can jump to it. Once a newer score is at least as large as an older one, nobody needs to jump from the older one again, because it goes out of reach first. Drop it, and the front is always the one to jump from.

## Questions that lead there

1. Show `question`. After landing on the 1, where can the next jump land? Which would you pick, and are you sure?
2. Try always landing on the biggest number in reach. What does that score here, and can you beat it?
3. Fix where the walk lands. Which positions could the last jump to position `i` have come from?
4. If you knew the best score at each of those, how would you get the best score at `i`?
5. Show `scan`, then step through it. Which position does the last number jump from, and how far back is it?
6. Why is the answer the last best score, even when an earlier one is larger?
7. How many scores does this read for 100,000 numbers when `k` is just as large? Which part of each step is slow?
8. The best score 2 is waiting when a best score of 4 is found. Is there any later position the 2 can reach but the 4 can't?
9. So what can you do with the 2? And with a new score that is smaller than the one before it?
10. If you always drop the beaten ones, what order are the rest in? Show `deque`, then step through it.
11. How many times can one position go in and come out?

## Traps

- **Landing on the biggest number in reach.** Ask: "What does that landing cost you on the next jump?" Let them run `greedy-trap`.
- **Reaching one position short.** Ask: "With `k = 1`, can position 1 be reached from position 0?" Let them run `short-reach-trap`.
- **Never letting the front go.** Ask: "How far back is the front now?" Let them run `expired-front`.
- **Starting fresh when every score in reach is negative.** Ask: "Can a walk begin in the middle of the row?" Let them run `all-negative`.
- **Returning the largest best score.** Ask: "Where must the walk end?" Let them run `example-4`.

## Prerequisites

- Dynamic programming over a single list.
- A deque, a list that adds and removes at both ends.
