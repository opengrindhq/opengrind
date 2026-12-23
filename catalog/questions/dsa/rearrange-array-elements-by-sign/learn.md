## Pattern

Two pointers into the output that move the same way: one marks the next free even place, the other the next free odd place.

## Key insight

Positives fill the even places and negatives the odd ones. Filling each kind from left to right, in reading order, keeps each sign's order.

## Questions that lead there

1. Show `question`. Which values have to keep their order, and which pairs can change order freely?
2. Place 0 needs a positive value. Which positive must it be? Show `move-forward`, then step through it.
3. Which values does the moving one pass? Why does that keep each sign's order?
4. What does the grid say about 200,000 values with all the positives first?
5. If you gather the positives as you read, what order are they in? Show `two-lists`, then step through it.
6. Why do the two lists always end together?
7. Look at the finished answer. At which places did the positives land, and at which the negatives?
8. So when you read a value, what do you need to know to write it straight into the answer? Show `free-places`, then step through it.
9. Why does each pointer move two places, and why does only one of them move?
10. Why not swap a value with the right sign into each place? Show `swap-trap`, then step through it.

## Traps

- **Swapping as you go.** Ask whether the value sent back still comes before the ones it used to lead. Let them run `order-broken-trap`.
- **Starting with the first sign seen.** Ask which sign the output must start with when the input starts negative. Let them run `starts-negative-trap`.
- **Moving a place on by one.** Ask which sign the very next place belongs to. Let them run `already-ordered`.

## Prerequisites

- Walking a list with an index.
- Even and odd indices.
