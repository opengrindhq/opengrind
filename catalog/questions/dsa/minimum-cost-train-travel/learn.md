## Pattern

Keep the cheapest cost to reach each station, and build each one from the stations before it. This is dynamic programming along a line.

## Key insight

The last ticket into a station starts at some earlier station. So its cheapest cost is the smallest sum of an earlier station's cheapest cost and one fare. Tickets only go forward, so those earlier costs are already final.

## Questions that lead there

1. Show `question`. What does the entry in row 1, column 3 mean? Why are some entries grey?
2. How would you find the answer with no cleverness at all? Show `routes`, then step through it.
3. Which station came up twice in that tree? Did its answer change the second time?
4. How many more routes are there each time we add a station?
5. Two routes reach station 2 at different costs. Can the dearer one ever be part of the best route?
6. So what one number is worth keeping for each station?
7. Suppose you know that number for every station before `j`. Which ticket could come last on the way to `j`? Show `boxes`, then step through it.
8. In what order must the boxes be filled, so that each one's inputs are final?
9. What if we always rode to the next station? Show `long-ticket`. And what if we always bought the cheapest next ticket? Show `cheapest-first`.

## Traps

- **Always riding to the next station.** Ask whether one long ticket can cost less than several short ones. Let them run `direct-beats-steps`.
- **Always buying the cheapest next ticket.** Ask what that ticket does to the fares after it. Let them run `greedy-trap`.
- **Reading the filler.** Ask which entries are real tickets. Let them run `filler-zero`: reading every row gives too small a total, but the answer is 12.
- **One station.** Ask what the trip costs when you are already there. Let them run `single-station`.

## Prerequisites

- Reading a grid by row and column.
- Recursion, for trying every route.
