## Pattern

Sort, then slide a window: the right end takes each request, and the left end moves forward while the window is too long.

## Key insight

After sorting, a start that is too early for one request is too early for every later one. So it can be dropped for good, and the left end never moves back. The requests in a window are then one unbroken run, counted from its two positions.

## Questions that lead there

1. Show `question`. Which requests does a window from 1 cover? Does the request at 4 count?
2. A window can start at any moment. Take one that starts where there is no request. Could you move it without losing any? Show `snap`, one stage at a time.
3. So which starts are worth trying?
4. How would you count for each of those starts? Show `every-start`, then step through it.
5. How many looks is that for 100,000 requests?
6. A window from 1 can't reach 5. In the list as given, what does that say about the next request? What if the times were in order?
7. So what can you do with the start at 1 when 5 arrives? Show `slide`, then step through it as far as the 5.
8. What happens to the starts when 9 arrives? Step to the end.
9. Could a crossed-out start ever be needed again?
10. The first and last request of the window fit. Do you need to look at the ones between them?
11. What does the check compare when the list isn't sorted? Show `not-sorted`, then step through it.
12. There is a loop inside a loop. How many times can each end move in total?

## Traps

- **Forgetting to sort.** Ask: "Is the first request in your window always the earliest?" Let them run `unsorted-trap`.
- **Leaving out the far end.** Ask: "Two requests are exactly one window apart. Do they fit together?" Let them run `boundary-inclusive`.
- **Cutting time into fixed blocks.** Ask: "What about a window that crosses from one block to the next?" Let them run `example-1` with blocks of 0 to 3, 4 to 7 and 8 to 11.
- **Counting different times, not requests.** Ask: "Three requests share a time. How many is that?" Let them run `example-2`.

## Prerequisites

- Sorting a list of numbers.
- A pass over a list with two positions.
