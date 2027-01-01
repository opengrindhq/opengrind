## Pattern

Counting equal groups. When every group has the same size, one multiplication replaces a loop that adds.

## Key insight

The area is a count of unit squares. There are `length` rows, and every row holds `breadth` squares. So the count is `length * breadth`.

## Questions that lead there

1. What does the area of a rectangle measure? Show `question`.
2. If you cut this rectangle into squares with sides of 1, how would you count them in code? Show `count-squares`, then step through it.
3. How much did the area grow at each step? Why was it the same every time?
4. How many squares are in one row, and how many rows are there? Show `equal-rows` up to every row.
5. So what one operation replaces the loops? Now show the area.
6. What does your code return when one side is 0? Does it need an `if`?
7. What would you get if you added the four sides instead? Show `edge-or-inside`, then step through it.

## Traps

- **Adding the sides.** This measures the edge, called the perimeter. Ask: "Are you measuring around the rectangle, or inside it?" Let them run `example-1`: the four sides add up to 14, but the area is 12.
- **Treating a square differently.** Side plus side is right for a side of 2, which hides the mistake. Let them run `one-by-one`: the sum is 2, but the area is 1.
- **Counting one row too many.** In the loop version, a loop that runs goes round once more than the length counts an extra row. Let them run `example-1`: it returns 16, not 12.

## Prerequisites

- Multiplying two integers.
- Writing a function that takes two values and returns one.
- A loop inside a loop, for the counting version.
