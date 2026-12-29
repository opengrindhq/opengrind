## Pattern

Prefix sums over exponents: turn a product of powers of two into a sum, store the totals once, then answer any range with one subtraction.

## Key insight

Multiplying powers of two adds their exponents. So the product of a range is 2 raised to the sum of its exponents, and two stored totals give that sum.

## Questions that lead there

1. Show `question`. Where do 2, 8, 16 and 64 come from? Could 90 use the same power twice?
2. Which bits of 90 are 1, and what is each one worth?
3. How would you answer one query with no cleverness? Show `every-range`, then step through the first line.
4. Step through the second and third lines. What is being done again?
5. What is 8 × 16 as a power of two? What happened to the exponents 3 and 4?
6. So what is the only thing a query needs to know about its range? Show `read-bits`, then step through it.
7. How could you get the sum of any range of exponents without adding it up again? Show `add-up`, then step through it.
8. Take index 3 in the totals. Which exponents does it cover? Is the exponent at index 3 one of them?
9. For the query from 1 to 2, which two totals do you read? Show `subtract`, then step through it.
10. The exponent can reach 408. How do you compute that power without a huge number?
11. Why not store products and divide them? Show `divided`, then step through it.

## Traps

- **Dividing stored products.** Ask: "After you take a remainder, is it still a multiple of the power you divide by?" Let them run `two-high-bits`.
- **Adding the powers, not multiplying them.** Ask: "What do 1 and 2 multiply to?" Let them run `wide-range-small-n`.
- **Reading the total at right.** Ask: "Does that total include the exponent at index right?" Let them run `example-1`: the query from 0 to 0 gives 1, not 2.
- **Listing the powers from the largest down.** Ask: "Which power is at index 0?" Let them run `example-1`: the first two answers swap.
- **Shifting 1 left by the whole exponent.** Ask: "How many bits does your integer type have?" In C++ or Java, let them run `limit-whole-range`, where the exponent is 261.

## Prerequisites

- Binary: what each bit of an integer is worth.
- Multiplying powers with the same base adds their exponents.
- Taking a remainder after each multiplication.
