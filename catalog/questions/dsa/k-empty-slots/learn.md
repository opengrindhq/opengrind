## Pattern

A sliding window over the day each lamp lights, with its smallest day kept at the front of a monotonic deque.

## Key insight

Turn the schedule round, so each lamp has a day. A pair of ends works if the first lamp to light between them does so after both ends are lit. A lamp that lights later than a newcomer can be dropped, because it also leaves the window sooner.

## Questions that lead there

1. Show `question`. Which lamps are lit at the end of day 2?
2. When lamp 5 lights, which lamps could pair with it if three must stand between them?
3. One of those is lit. Is that enough? Show `each-day`, then step through it to day 4.
4. How many looks is that for 100,000 lamps with a gap of 50,000?
5. In the grid, what does the top of each lamp's colour tell you? What if you knew only that for every lamp?
6. For two ends, from which day are both lit? Show `pairs`, then step through it. What must be true of the blue columns?
7. Do you need every lamp between, or just one of them? Which one?
8. The first pair that works has been found. Can you stop?
9. Lamp 5 lights on day 4 and comes in after lamp 4, which lights on day 8. Can lamp 4 still be the first to light in any later window?
10. If you always drop those, what order are the rest in? Show `deque`, then step through it.
11. When does the front have to go?

## Traps

- **Checking only the two ends.** Ask: "Both ends are lit. What about the lamp between them?" Let them run `interior-on-trap`.
- **Comparing with the earlier end.** Ask: "On that day, is the other end lit yet?" Let them run `example-1`.
- **Keeping a front that has become the left end.** Ask: "Is that lamp still between the two ends?" Let them run `example-4`.
- **Watching one lamp too few.** Ask: "How many lamps are between the ends? Is the one beside the left end among them?" Let them run `sawtooth`.
- **Reading the front when the gap is zero.** Ask: "Who is waiting when no lamp stands between?" Let them run `example-3`.

## Prerequisites

- Turning a list round, so that a value becomes a position.
- Moving a window along a list.
- A deque, a list that adds and removes at both ends.
