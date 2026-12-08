## Pattern

Order the values first, then test neighbouring groups from the largest end down.

## Key insight

Once the lengths are in order, a triple is a triangle exactly when the two shorter lengths sum to more than the longest. If the largest length cannot be used with the two below it, no other triple that uses it can work either, because the two below it are the best possible partners. So the first passing group, counting down from the top, is the answer.

## Questions that lead there

1. How many triples are there for 10,000 lengths? Is checking them all reasonable?
2. Take three lengths that do not form a triangle. Which one is the reason?
3. If the two smaller sides are as large as they can be, what can you say about the largest side?
4. Once the lengths are in order, which three lengths are the strongest candidates for the largest perimeter?
5. What does that let you skip?

## Traps

- **Taking the three largest.** Ask: "Could a short triple beat a long one that fails the test?" Let them run `giant-side-trap`.
- **Equal sums.** Ask whether two sides of 1 and 2 with a third side of 3 make a shape. Let them run `exactly-three-no-triangle`.

## Prerequisites

- Ordering a list of numbers.
- The triangle inequality: the two shorter sides sum to more than the longest.
