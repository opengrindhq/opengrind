## Pattern

Turn each query into a place within one loop. Write down the running totals once, then use binary search on them for each query.

## Key insight

The train is at the last stop that has already begun. The minute each stop begins is the same for every query, and these minutes only grow. So write them down once, then search them.

## Questions that lead there

1. Show `question`. How many stops does one loop have for three stations? Which stations get two stops in a row?
2. How long is one loop here? Where is the train at minute 13, and which earlier minute is that the same as?
3. How would you answer one query with no trick at all? Show `walk`, then step through it.
4. Which work is repeated when the next query comes? How many looks could 100,000 queries take?
5. At which minute does each stop begin? Does that depend on the query?
6. How do you get the next stop's first minute from this one's? Show `first-minutes`, then step through it.
7. You have the list and a minute t. Which box tells you where the train is?
8. You test one box in the middle, and that stop begins after t. What do you know about every stop past it?
9. Show `search`, then step through it. For query 2, a stop begins at exactly minute 2. Which stop is the answer?
10. Show `off-by-one-stop`. Why is the answer right for query 7 and wrong for query 3?

## Traps

- **Missing the first minute of a stop.** Ask at which station the train is in the very first minute of a stop. Let them run `boundary-minutes`: minute 3 gives station 1 instead of 2.
- **One stop at each end.** Ask how many times the train waits at the last station before it is back at the one before it. Let them run `example-1`: with only one stop at each end, minute 13 gives station 2 instead of 1.
- **Forgetting the loop.** Ask what happens to a minute after the first loop is over. Let them run `example-1`: minute 13 is past the end of the list.
- **Returning the stop, not the station.** Ask which station stop 4 is. Let them run `example-1`: minute 9 is at stop 4, but at station 2.
- **Walking for every query.** Ask how many stops a late minute walks past. Let them run `random-stops`.

## Prerequisites

- Remainders, to find a place within something that repeats.
- Adding values up one by one, and keeping each total.
- Halving a sorted list to find a place in it.
