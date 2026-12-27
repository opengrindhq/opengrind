## Pattern

One pass over the transactions, looking up when each ID was last used.

## Key insight

Times never go down, so the latest earlier use of an ID is the closest one. If it is more than 10 minutes back, no older use can be closer, so one stored minute for each ID is enough.

## Questions that lead there

1. Show `question`. Which ID comes back, and how many minutes pass each time?
2. How would you find the first repeat with no cleverness at all?
3. Show `look-back`, then step through it. How many pairs does one comparison settle?
4. About how many pairs is that for 100,000 transactions?
5. Stand on the 701 at minute 36. It has two earlier uses. Which one would you check first, and why?
6. If that one is too far back, could an older one be close enough?
7. So what is the least you need to remember about each ID?
8. Show `latest-use`, then step through it. At minute 27 the earlier 701 is too far back. What should the map hold after that step?
9. When a lookup finds nothing, or a use too far back, which pairs does that rule out?
10. What goes wrong if you never replace the stored minute? Show `first-use`, then step through it.
11. Should you store the current minute before or after the check?

## Traps

- **Measuring from the first use.** Ask: "The first use is long gone. What about the one after it?" Let them run `gap-resets`.
- **Storing before checking.** Ask: "If this minute is already stored, what will the check find?" Let them run `example-3`.
- **Missing a gap of exactly 10.** Ask: "Does at most 10 include 10?" Let them run `two-same-in-window`.
- **Saying yes to any ID that comes back.** Ask: "Does it matter how long ago it was used?" Let them run `example-2`.
- **Looking forward from each transaction.** This finds the ID that starts first, not the repeat that happens first. Ask: "Which transaction is the first repeat?" Let them run `repeat-order`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
