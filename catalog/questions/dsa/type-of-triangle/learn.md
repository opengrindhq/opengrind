## Pattern

Classify a set of values by a validity test first, then by how many values repeat.

## Key insight

A shape is only a triangle when every side is shorter than the other two together. Equal sides say what kind of triangle it is, but they cannot make it one.

## Questions that lead there

1. What must be true of three lengths before they can be called a triangle at all?
2. Take two sides of length 4 and one of length 9. Can they meet?
3. Which pairs of sides do you need to check? Is one pair enough?
4. Once the shape passes, how do you tell equilateral, isosceles and scalene apart?
5. What happens to a flat line, where two short sides add up to exactly the long one?

## Traps

- **Trusting equal sides.** Ask: "Can those two sides reach the long one?" Let them run `equal-pair-trap`.
- **Checking one pair only.** Ask: "Which other pairs did you skip?" Let them run `first-two-trap`.
- **Accepting a flat line.** Ask: "Does a line with no height make a triangle?" Let them run `flat-line`.

## Prerequisites

- Comparing numbers and adding them.
- Counting distinct values in a short list.
