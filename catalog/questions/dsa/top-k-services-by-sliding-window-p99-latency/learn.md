## Pattern

Filter, group by a key, turn each group into one number, then rank the groups.

## Key insight

Each counted call belongs to one service, so one pass can build every service's list. A service's 99th percentile then depends only on its own list, sorted. Below 100 calls it is the slowest call. From 100 calls on, it isn't.

## Questions that lead there

1. Show `question`. Which calls are from the last hour? What is the latest time, and what do you subtract?
2. The call at 400 is exactly one hour old. Does the rule let it in?
3. How would you find one service's recent latencies with no cleverness? What does that cost when there are 100,000 services?
4. How many services does one call belong to? So how many passes over the log do you need?
5. Show `last-hour`, then step through it. Why do the two slowest calls join no list?
6. auth has three calls. What is 99 × 3 ÷ 100, rounded up? Which place in its sorted list is that?
7. Show `percentile`, then step through it. Why was the rank the last place every time?
8. How many calls does a service need before its rank is not the last place?
9. auth and pay tie. Who goes first? Show `order`, then step through it.
10. Show `one-too-high` with only the two lists. Which place is right for 100 calls? Then show the right rank, and the slip.

## Traps

- **Letting in the call that is exactly an hour old.** Ask whether 3600 is greater than 7200 - 3600. Let them run `window-edge`.
- **Forgetting the hour.** Ask which service had the slowest call, and when. Let them run `window-keeps-last-second`.
- **Reading a list that isn't sorted.** Ask what auth's list ends in before it is sorted. Let them run `example-4`.
- **Using the rank as an index.** Ask which place index 99 is, counting from 1. Let them run `floor-index-trap`.
- **Always taking the slowest call.** It passes every small test. Ask what the rank is for 100 calls. Let them run `floor-index-trap`.
- **Turning the whole sort round.** That puts the highest number first, but it also puts tied names in reverse. Let them run `tie-by-name`.
- **Assuming there are always k services.** Ask what comes back when only one service called. Let them run `example-3`.

## Prerequisites

- Grouping items by name in a hash map.
- Sorting a list, and sorting by one thing and then another.
- Rounding a division up with whole numbers.
