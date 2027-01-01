## Pattern

Count pairs, not fours: label every pair of points, count pairs of labels with a hash map, then take back what was counted twice.

## Key insight

Two segments with the same direction on different lines fix a whole shape. Only parallelograms are counted twice, and their diagonals give them away, because they have the same middle.

## Questions that lead there

1. Show `question`. Which four points make a shape with parallel sides? Can they find one that doesn't count?
2. How would you count them with no cleverness at all? Show `every-four`, then step through it.
3. Why does a parallelogram add only 1 there, though it has two parallel pairs? How many sets do 500 points make?
4. Suppose I hand you two parallel segments on different lines. What is left to choose?
5. What would you write down about one segment, so that its partners are easy to find? Show `label-segments`, then step through it.
6. Two segments have the same direction and the same line number. Why don't they count?
7. A direction has 3 segments on one line and 1 on another. How many pairs make a shape? Show `count-directions`, then step through it.
8. The total says 5, and we found 3 by testing every four. Which shapes came up twice?
9. What is true of a parallelogram's diagonals and of no other shape's? Show `take-back`, then step through it.

## Traps

- **Counting a parallelogram twice.** Ask how many pairs of parallel sides a rectangle has. Let them run `rectangle-box`.
- **Pairing segments on one line.** Ask what shape three points in a row make. Let them run `example-3`.
- **Not dividing the step down.** Ask whether `(4, 0)` and `(2, 0)` point the same way. Let them run `example-2`.
- **Keeping the order of the points in the direction.** The same segment read backwards gets another label. Let them run `rectangle-box`.
- **Taking back two segments that lie along one line.** They can have the same middle and still be no diagonals. Let them run `all-collinear`.

## Prerequisites

- Hash maps that count things, and maps inside maps.
- The direction of a segment as a step across and up.
- The greatest common divisor of two numbers.
