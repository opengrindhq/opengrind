## Pattern

Greedy by soonest end. Each event needs a day of its own, so settle the event with the least time to wait first.

## Key insight

An event that ends sooner can be given its first free day at no cost. Any event settled later ends no sooner, so in any plan the two could swap days and both would still count.

## Questions that lead there

1. Show `question`. Which events are fighting over the same days?
2. Go through the days in order. On day 1, which open event would you attend, and why can the others wait?
3. Show `day-scan`, then step through it. How much looking does each day cost for 100,000 events?
4. Say a plan gives the longer event the earlier day. Show `swap` up to some plan. What happens if the two trade days?
5. Show the swap. Why does the longer event always fit on the other's day?
6. So in what order can you settle the events, and which day does each one get? Show `walk`, then step through it.
7. When an event finds no free day, why would dropping a different one gain nothing?
8. If days 1 to 1,000 are taken, how do you find the next free one without trying each? Show `jumps`, then step through it.
9. In `jumps`, what did the lookup for `[1, 3]` do for the lookup after it?
10. Would sorting by first day work just as well? Show `by-start`, then step through it.

## Traps

- **Sorting by start day.** Ask which event can wait: the one that ends soon, or the one that ends late? Let them run `wide-event-trap`.
- **Trying only the start day.** Ask whether an event is lost when its first day is taken. Let them run `start-day-only-trap`.
- **Forgetting the end of the range.** The first free day may come after the event is over. Ask what happens to the second event in `same-day-pair`.

## Prerequisites

- Sorting pairs by one field.
- Maps, to look up the next day to try from a taken day.
- Saying why a greedy step is safe, at least informally. A union-find helps, but can be met here for the first time.
