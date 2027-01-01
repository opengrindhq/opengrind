## Pattern

A difference array for many range updates, then prefix sums to count inside any range.

## Key insight

Taking back a query lowers its candles by one. So the candles at K inside it leave the count, and the candles at K + 1 inside it join. Two running counts give both numbers for any range.

## Questions that lead there

1. Show `question`. How high is candle 2 when all three queries are applied?
2. How would you find the best query to remove with no cleverness at all? Show `try-each`, then step through it.
3. In that run, how is each line different from the top line?
4. A candle at height K is inside the query you take back. What happens to the count?
5. Which other candles inside the query change the count? Which ones don't?
6. So what three numbers give the count after a removal?
7. Before that, we need the heights. Inside one query, how does the height change from one candle to the next? Show `changes`, then step through it.
8. How do you get the heights back from those changes? Show `totals`, then step through it.
9. You have the count of green candles up to every position. How many are inside candles 2 to 4? Show `removal`, then step through it.
10. What if a query ends at the last candle? Where does its drop go?

## Traps

- **Forgetting the candles that arrive.** Ask what happens to a candle at K + 1 inside the query. Let them run `rise-into-k-trap`.
- **Keeping every query.** Ask whether removing nothing is allowed. Let them run `far-apart-singles`.
- **Dropping at R instead of after it.** Ask whether candle R is raised. Let them run `single-candle-one`.
- **Subtracting the count at L.** Ask whether candle L is inside the query. Let them run `zero-height-gap`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
