## Pattern

A sliding window that needs its few largest values, kept with a max-heap and lazy deletion: old values are thrown away only when they come out.

## Key insight

You don't have to find the value that leaves the window. It does no harm inside the heap. When it comes out, its position shows it is left of the window, and the window never moves back, so throw it away then.

## Questions that lead there

1. Show `question`. What are the two largest values in the first window? And in the second?
2. How would you get every list with no cleverness? Show `every-window`, then step through it. What are the grey cells?
3. How much sorting is that for 100,000 values and a window of 50,000?
4. When the window slides one place, how many values join, and how many leave?
5. What could hold the values so that the largest is always quick to get?
6. The 4 has left the window, but it is buried in the heap. Do you have to find it now? When would it cause trouble?
7. When it does come out, how can you tell that it is old? Could it ever be needed again?
8. Show `lazy-heap`, then step through it. In the second window, what comes out of the heap, in order?
9. The first window listed 7 and 4. What must happen to them before the window slides?
10. At the last step, which old value is still in the heap? Why is that fine?

## Traps

- **Never checking positions.** Ask: "The big one slid out. What stops it from being listed again?" Let them run `expired-giant`.
- **Clearing old values once per window.** Ask: "The 7 came out and is inside. Does that mean the next one out is inside too?" Let them run `example-1`, where the second window comes out as 7, 4 instead of 7, 2.
- **Forgetting to put the listed values back.** Ask: "How many windows does the 7 belong to?" Let them run `example-1`; the heap runs empty.
- **Keeping only the largest few values.** Ask: "The 4 can't beat the 50 today. What about after the 50 leaves?" Let them run `peak-inside`.
- **Merging equal values.** Ask: "The window holds four values, all the same. How many do you list?" Let them run `all-negative-equal`.

## Prerequisites

- Moving a window over a list with a start and an end.
- What a heap gives you: the largest value it holds, and the cost of adding and removing.
- Storing a pair, a value with its position, in a heap.
