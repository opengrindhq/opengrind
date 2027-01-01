## Pattern

Complement counting in one pass: at each end position, take the subarrays that don't count away from all that end there.

## Key insight

A product is odd only when every factor is odd. So among the `i + 1` subarrays that end at position `i`, the ones that don't count are those that start inside the run of odd numbers ending there. There are exactly as many as that run is long.

## Questions that lead there

1. Show `question`. Which of its subarrays have an even product? Count them by hand.
2. What makes a product even? Do you ever need to multiply?
3. How would you count them with no cleverness at all? Show `every-start`, then step through it. What does each start read again?
4. Settle the same grid by columns. How many subarrays end at position `i`?
5. Of those, which have an odd product? What must they be made of?
6. So where can such a subarray start? How many such starts are there?
7. Show `odd-run-walk`, then step through it. Before each step, ask for the odd run and the number added.
8. Why do all the other starts give an even product?
9. What happens to the run at an even number, and at an odd one?

## Traps

- **Adding up per even number.** A subarray with two even numbers is counted twice. Let them run `two-evens-trap`: it gives 4, not 3.
- **Never setting the run back to 0.** Odd numbers before the last even one are then crossed out too. Let them run `example-4`: it gives 7, not 16.
- **Adding the run itself.** That counts the odd products. Let them run `example-2`: it gives 6, not 0.
- **Testing for odd with `x % 2 == 1`.** In C++, Java and JavaScript a negative odd number leaves -1. Let them run `single-odd`. In Python this test is fine.
- **Multiplying the values.** In JavaScript a large product is rounded, and an odd one can turn even. Let them run `value-limit-odd`.
- **A 32-bit total.** In C++ and Java, `all-even-big` needs a 64-bit total.

## Prerequisites

- Arrays and a single pass over them.
- Odd and even numbers, and the remainder operator.
