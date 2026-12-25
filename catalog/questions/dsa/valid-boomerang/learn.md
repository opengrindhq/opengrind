## Pattern

A direct geometry check: two steps from one point, compared by multiplying instead of dividing.

## Key insight

Three points are on one line when the steps from the first point to the other two run along one line. Then one step is the other one stretched, so multiplying crosswise gives two equal products. Two equal points also give equal products, so one comparison covers both rules.

## Questions that lead there

1. Show `question`. Do these three points bend? How could code tell?
2. Stand on the first point. What two numbers describe the step to another point?
3. Show `one-line`, and step to the second arrow. How is the longer step made from the shorter one?
4. You could compare up divided by across. When does that division fail?
5. Take the across of one step and the up of the other, both ways round. What should happen on a line? Step through the rest of `one-line`.
6. What do you expect when the points bend? Show `a-bend`, then step through it.
7. What do the two products do on a vertical line? Show `straight-up`, then step through it.
8. What if two of the points are the same? Do you need another check?

## Traps

- **Checking only that the points are different.** Ask: "Can three different points still sit on one straight line?" Let them run `increasing-line`.
- **Dividing whole numbers to get slopes.** Here 1/3 and 2/5 both become 0, so a bend looks like a line. Ask: "Are these two slopes really equal?" Let them run `close-slopes`.
- **Dividing on a vertical line.** The across is zero, so the division fails. Ask: "What is the slope here?" Let them run `example-2`.
- **Asking for every x and every y to differ.** Two points may share an x and still be part of a bend. Let them run `shared-axis`.

## Prerequisites

- Coordinates: how far across and how far up a point is.
- Multiplying with zero and with negative numbers.
