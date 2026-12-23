## Pattern

The water over each column is set by the tallest column on each side. Work those out once, or walk in from both ends so that only the lower side matters.

## Key insight

Water over a column rises to the lower of two heights: the tallest from the left end up to it, and the tallest from it to the right end. With a pointer at each end, the shorter side already knows its level. The column under the other pointer is at least as tall as anything seen from this side.

## Questions that lead there

1. Show `question`. Pick the low column in the middle of the pool. Why is there water on top of it?
2. Look at one column only. What decides how high the water over it can stand? Show `each-column`, then step through it.
3. What happens over a column that is the tallest on one of its sides?
4. What does looking both ways cost for 20,000 columns? Which looks are repeated?
5. If you know the tallest up to one column, what do you need to find the tallest up to the next? Show `left-pass`, then step through it.
6. Look at the shading at the right end. Can water really stand there? What is missing?
7. Now each column has two boxes. What is left to do? Show `lower-box`.
8. The level only uses the lower box. Standing at both ends of the row, when are you sure which side is lower?
9. Show `walk-in`, then step through it. At each step ask: "Could a grey column change this sum?"
10. If they ask for another way, or the columns arrive one at a time, show `layers`. When a taller column arrives, which pool can we close?

## Traps

- **Filling between neighbouring peaks.** A small peak inside a big pool doesn't hold the level down. Let them run `wa-neighbouring-peaks`.
- **Only the tallest from the left.** Water runs off where nothing tall is on the right. Let them run `wa-left-running-max`.
- **Filling everything to the tallest column.** The lower wall sets the level. Let them run `wa-fill-to-tallest`.
- **One level for each side of the tallest column.** The level can step up on the way to it. Let them run `wa-one-level-per-side`.
- **Negative water.** A column taller than both sides holds nothing, not less than nothing. Let them run `edge-peak-in-middle`.

## Prerequisites

- Arrays, and carrying the largest value so far through one pass.
- Two pointers moving toward each other.
- For the layers only: a stack.
