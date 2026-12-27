## Pattern

Breadth-first search that notes every way into each square, then a walk back along the notes to build one shortest route or all of them.

## Key insight

The first time a square is reached gives its fewest moves. Another square that reaches it in the same number of moves is just as good a way in, so note both. Every note leads one move nearer the start, so every walk back is a shortest route.

## Questions that lead there

1. Show `question`. Why are there two answers here, and what do they share?
2. How would you find every route with no cleverness at all? How many could there be after six moves?
3. Many routes pass through the same square. What would you want to know about that square, so you never work it out twice?
4. In what order should you take squares, so the first time you reach one is also the shortest way there?
5. Show `search`. Its first two calls start in the centre. What happens there, and what should each kind of question return?
6. Step on to the search from corner 0, until 5 is taken. One jump goes back to 0. Why leave 0 alone?
7. Step until 3 is taken. Square 8 has been reached already. Is the way through 3 any longer? What should we note?
8. The search is over. How do the notes give you one route? Show `walk-back`, then step through it.
9. What happens where a square has two notes? Can any walk back get stuck, or come out longer?

## Traps

- **Keeping one note.** Ask: "Can two different squares reach this one in the same number of moves?" Let them run `corner-to-corner-8x8`.
- **Noting every square that jumps here.** Ask: "Is that square nearer the start, or further away?" Let them run `example-2`, where the walk back never ends.
- **Checking only the square's number.** Ask what a jump off the right edge gives. Let them run `example-1`.
- **Walking back from a target never reached.** Ask: "What is in the target's note if no route exists?" Let them run `example-3`.
- **Start and target the same.** Ask whether zero moves means no route. Let them run `same-square`.
- **Keeping notes from an earlier call.** Ask: "What is already in the notes when the second call begins?" Let them run `example-1`.

## Prerequisites

- Breadth-first search, with a queue.
- Turning a square's number into a row and a column, and back.
- Recursion that tries each choice and steps back.
