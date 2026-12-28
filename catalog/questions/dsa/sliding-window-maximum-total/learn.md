## Pattern

A moving range that needs its largest value each day, kept with a monotonic deque: only the restaurants that can still be picked wait in it.

## Key insight

Once a newer restaurant costs at least as much, the older one can never be a better pick, because it leaves the range first. Drop it. The ones still waiting go down in cost, so the front is always the day's pick.

## Questions that lead there

1. Show `question`. Which restaurants can day 1 visit? And day 2?
2. You may visit the same restaurant twice. So does today's pick limit tomorrow's?
3. Then what is the best total made of? Show `every-day`, then step through it. What are the grey cells?
4. How many reads is that for 100,000 days and a window of 100,000?
5. Say you remember only the largest cost. What do you do when that restaurant drops out of range?
6. Restaurant 4 costs 3, and restaurant 5 arrives and costs 5. Is there any day left that can visit 4 but not 5?
7. So what can you do with restaurant 4? And with one that costs less than those ahead of it?
8. If you always drop the beaten ones, what order are the rest in? Show `waiting-line`, then step through it.
9. When does the front have to go? Show `stale-front`, then step through it.
10. How many times can one restaurant join and leave?

## Traps

- **Never letting the front go.** Ask: "On day 3, can you still visit the first restaurant?" Let them run `expired-max-trap`.
- **Letting the front go one day late.** Ask: "With a window of one, how many restaurants can be waiting?" Let them run `example-3`.
- **Adding before the first range is full.** Ask: "How many restaurants must be in before day 1 can pick?" Let them run `example-1`.
- **Remembering only the largest cost.** Ask: "The 7 has left. Was the 6 worth remembering?" Let them run `example-4`.
- **Using each restaurant only once.** Ask: "Does the statement stop you going back?" Let them run `wide-range-peak`.
- **Stuck on equal costs.** The older one may go, because the newer one stays longer. Keeping both also gives the right total.

## Prerequisites

- Moving a range over a list with two positions.
- A deque, a list that adds and removes at both ends.
