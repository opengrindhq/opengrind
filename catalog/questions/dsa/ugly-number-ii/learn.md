## Pattern

Build a sorted sequence from smaller members, one step at a time, by taking the smallest candidate from a few sources.

## Key insight

Every ugly number after 1 is an earlier ugly number times 2, 3 or 5. So the list can be built from itself. Each factor's candidates come out in order, so three pointers that only move forward are enough to pick the next number without any sorting.

## Questions that lead there

1. How many integers do you have to test before you reach the 1,690th ugly number?
2. Is every ugly number a product of a smaller ugly number and one of 2, 3 or 5?
3. For factor 2, which earlier number is the next one to try? Does that pointer ever need to move back?
4. When two products are equal, how many pointers should move, and why?
5. What is the smallest candidate at each step, and is it always the next ugly number?

## Traps

- **Moving only one pointer on a tie.** Let them run `tied-candidates`. Ask what the list shows after the two products are equal.
- **Forgetting the factor 5.** Let them run `five-trap`. Ask which factors the question allows.

## Prerequisites

- Lists and indices.
- Prime factors of a number, and dividing out a factor.
- Merging sorted sequences, in the form of picking the smallest front element.
