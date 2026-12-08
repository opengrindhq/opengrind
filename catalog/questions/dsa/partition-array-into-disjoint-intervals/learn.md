## Pattern

Track the largest value on the left as the cut moves right, and move the cut only when a value forces it.

## Key insight

A cut is good when the largest value on the left is no bigger than the smallest value on the right. Whenever a value is smaller than the current left maximum, it has to join the left part. That pushes the cut past it, and the new left maximum is the largest value seen so far.

## Questions that lead there

1. For one cut to be good, which two numbers have to be compared?
2. If you move the cut one step right, which values change on the left side?
3. When does a value force the cut to move?
4. After the cut moves, what is the largest value on the left? Is it the forcing value?
5. Do you need to look at the right side at all, if you track the left side well?
6. What happens when two values are equal and sit next to the cut?

## Traps

- **Taking the first bump.** Ask whether a small value later in the array can rule out an early cut. Let them run `peak-trap`.
- **Forgetting the left maximum.** Ask what the largest value on the left is after the cut moves past a small value. Let them run `forget-max-trap`.
- **Rejecting equal values.** Ask whether a value equal to the left maximum can cross the cut. Let them run `flat-run`.

## Prerequisites

- Running maximums over an array.
- Reasoning about a split point by comparing the two sides.
