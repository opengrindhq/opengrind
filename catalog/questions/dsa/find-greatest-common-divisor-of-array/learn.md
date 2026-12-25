## Pattern

Make a problem smaller without changing its answer. Replace a pair of values with a smaller pair that has the same common divisors.

## Key insight

Lay pieces as long as one value along the other. Any number that divides both values also divides the part left over, and the other way round. So the piece and the part left over have the same greatest common divisor as the pair we started with.

## Questions that lead there

1. Show `question`. Which two values matter here, and does the order of the list tell you where they are?
2. How large can the answer be, at most? Why?
3. Show `count-down`, then step through it. Why does 5 fail, when it divides the smallest value?
4. Why can we stop at the first number that divides both?
5. How many tries would 999 and 1000 need?
6. Suppose a number divides both 11 and 5. Take two 5s out of 11. Must it divide what is left?
7. Does it work the other way: must a number that divides 5 and 1 also divide 11?
8. Show `shrink`, then step through it. Which cells become the next b?
9. What does the first step do when a starts as the smaller value?
10. When do we stop, and which of the two values is the answer?
11. What if we take in every value of the list? Show `every-value`, and ask which value makes the result drop.

## Traps

- **Taking in every value.** Ask which values the question names. Let them run `shared-middle`: it returns 3, not 6.
- **Using the first and the last value.** Ask whether the list is sorted. Let them run `far-ends`: it returns 2, not 1.
- **Stopping when b is 1.** Ask which variable holds the answer when the loop ends. Let them run `example-2`: it returns 5, not 1.

## Prerequisites

- The remainder of a whole-number division.
- One pass over a list to find its smallest and largest values.
