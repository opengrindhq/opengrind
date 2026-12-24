## Pattern

Dynamic programming sped up with a monotonic deque: each answer needs the largest of the last `k` answers, and the deque keeps that one at the front.

## Key insight

The best sum ending at a position is its own value, plus the largest best sum in reach if that is above 0. Once a newer sum is at least as large as an older one, the older one is never carried again, because it goes out of reach first. Drop it, and the front is always the one to carry.

## Questions that lead there

1. Show `question`. After picking the 5, which positions can the next pick be at? Why might you take the -3?
2. Fix where the pick ends. What two things can come before the number at position `i`?
3. If every best sum in reach is negative, what should position `i` carry?
4. Show `scan`, then step through it. Which earlier position does the 4 carry from, and why not from the 5?
5. Why is the answer not always the last best sum?
6. How many sums does this read for 100,000 numbers when `k` is just as large? Which part of each step is slow?
7. What if the largest sum were always on top of something? Show `heap`, then step through it. When can you not trust the top?
8. The best sum -1 is waiting when a best sum of 1 is found. Is there any later position that can reach the -1 but not the 1?
9. So what can you do with the -1? And with a sum that is smaller than the one before it?
10. If you always drop the beaten ones, what order are the rest in? Show `deque`, then step through it.
11. How many times can one position go in and come out?

## Traps

- **Carrying a negative sum.** Ask: "What if every sum in reach is negative?" Let them run `negative-prefix`.
- **Only the neighbour.** Ask: "Must the next pick be the very next position?" Let them run `adjacent-trap`.
- **Reaching one position short.** Ask: "With `k = 4`, can position 4 follow position 0?" Let them run `wide-gaps`.
- **Letting the front go one step late.** Ask: "How far back is the front now?" Let them run `example-4`.
- **Returning the last best sum.** Ask: "Must the best pick use the last number?" Let them run `example-4`.

## Prerequisites

- Dynamic programming over a single list.
- A deque, a list that adds and removes at both ends.
- What a heap gives you: the largest item, and the cost of adding and removing.
