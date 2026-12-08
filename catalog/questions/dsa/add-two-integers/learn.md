## Pattern

A direct calculation with one operator. The work is in checking the signs.

## Key insight

Addition already handles every sign. A negative input lowers the total, and the operator does that without any special case.

## Questions that lead there

1. What is the total when one number is zero?
2. What happens to the total when one of the numbers is negative?
3. When is the total larger in size than either input, and when is it smaller?
4. Does your method treat a negative number differently from a positive one? Should it?

## Traps

- **Adding the sizes and ignoring the signs.** Ask what the total is for a negative and a positive number of different sizes. Let them run `mixed-sign-trap`.

## Prerequisites

- Integer arithmetic with negative numbers.
