## Pattern

One pass over the list, looking up where each number's last copy was.

## Key insight

The last copy of a number is the nearest one behind you. If it is more than k back, every older copy is too, so one stored position for each number is enough.

## Questions that lead there

1. Show `question`. Which numbers repeat, and how far apart are their copies?
2. How would you check this with no cleverness at all? Which pairs can you leave out from the start?
3. Show `next-k`, then step through it. How many pairs does one comparison settle?
4. About how many comparisons is that for 100,000 numbers when k is 50,000?
5. Stand on the last 6. It has two earlier copies. Which one is worth checking first?
6. If that copy is too far back, could an older one be close enough?
7. So what do you need to remember about each number as you walk?
8. Show `last-copy`, then step through it. At the second 6, the copy is too far back. What should the map hold after that step, and why?
9. A lookup finds nothing, or a copy too far back. Which pairs does that rule out?
10. Does a pair exactly k apart count?

## Traps

- **Saying yes for any repeat.** Ask: "Does it matter how far apart the two copies are?" Let them run `far-repeat`.
- **Missing a pair exactly k apart.** Ask: "If k is 2, do positions 0 and 2 count?" Let them run `exact-boundary`.
- **Keeping only the first position of a number.** Ask: "The first copy is far behind. What about the one after it?" Let them run `later-copies-close`.
- **Comparing every close pair on a long list.** Ask how many comparisons that is when k is nearly as large as the list. Let them run `far-large`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
