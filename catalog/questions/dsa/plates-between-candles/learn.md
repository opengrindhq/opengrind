## Pattern

Prefix sums, with two more lists that say where the nearest candle is. Work them out once, then answer any query with a few lookups.

## Key insight

Only two candles matter in a query: the first one inside it and the last one inside it. When the first comes before the last, the plates that count are exactly the plates between them. With fewer than two candles, none count.

## Questions that lead there

1. Show `question`. Why does the plate at index 2 count for one query and not for the other?
2. Walk one query from left to right. When you meet a plate, can you count it yet? Show `one-walk`, then step through it.
3. What happens to a plate that is still waiting when the query ends?
4. What does that walk cost for 100,000 long queries? Show `every-scan`, then step through it. Which places were read before?
5. Look at a query with many candles. If you took away the ones in the middle, would the answer change?
6. So which two candles decide a query? Show `two-candles`, then step through it. What happens with one candle, and with none?
7. The row never changes. How could you know the number of plates between two places without walking? Show `count-plates`, then step through it.
8. How would you find the first candle from every place on, in one pass? Which way would you walk? Show `fill-next`, then step through it.
9. What changes for the last candle at or before each place?
10. Now answer a query with lookups only. Show `look-up`, then step through it.
11. What goes wrong if the left candle is searched for backwards from `l`? Show `outside`, then step through it.
12. What do the stored lists cost to build, and what does one query cost now?

## Traps

- **Taking a candle from outside the query.** Ask: "Is that candle inside the query?" Let them run `outside-trap`.
- **Forgetting the candle on the right.** Ask: "What stops the plates at the end of a query from counting?" Let them run `no-right-trap`.
- **Subtracting without checking for a pair.** Ask: "What if the first candle is past the last one?" Let them run `plates-at-edges`.

## Prerequisites

- Lists and strings, with indices starting at 0.
- One pass over a list to build a second list.
- Ranges that include both ends.
