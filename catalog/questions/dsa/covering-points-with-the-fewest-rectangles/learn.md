## Pattern

Greedy on sorted positions. Sort by x, then decide each x once, comparing it with the right edge of the last rectangle.

## Key insight

Start a rectangle exactly at the leftmost uncovered point. Any rectangle that covers that point starts there or further left, and sliding it right to the point never loses one, because nothing uncovered lies further left.

## Questions that lead there

1. Show `question`. Which of these points could share one rectangle? Does the height of a point ever stop you?
2. Look at the leftmost point. Some rectangle must cover it. How far right can that rectangle start?
3. Show `slide` up to the rectangle that starts early. What does it cover, and what does it waste?
4. Slide it right until it starts at the point. Can it lose a point it covered before? Why not? Show the last stage.
5. That rectangle stands. What do you do with the points left? Show `rounds`, then step through it.
6. How much does each round read? What does that come to for 100,000 points that need a rectangle each?
7. In which order did the rounds need the points? How could you get that order once?
8. Now you walk in that order. What is the one thing to remember about the rectangles so far? Show `walk`, then step through it.
9. The next x is exactly on the last rectangle's right edge. Is it covered?
10. Look at the green x values at the end of `walk`. Can one rectangle cover two of them? What does that say about the fewest rectangles?

## Traps

- **Counting the edge as outside.** Ask whether a rectangle from 0 to 2 covers a point at x = 2. Let them run `boundary-trap`.
- **Forgetting to sort.** Ask what happens when a point left of the last rectangle comes next. Let them run `unsorted-mix`.
- **Laying rectangles edge to edge.** Ask what the second rectangle covers between its start and the next point. Let them run `example-1`.
- **Sorting numbers as text in JavaScript.** Ask what a plain `sort()` does with 4 and 12. Let them run `example-1`.

## Prerequisites

- Sorting a list of numbers.
- Telling whether a number lies in a range whose ends count.
- Saying why a greedy step is safe, at least informally.
