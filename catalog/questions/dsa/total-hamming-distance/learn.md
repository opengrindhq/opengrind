## Pattern

Add up a table of pairs by columns instead of by rows. In one bit column, the pairs that differ are counted by one product.

## Key insight

Two numbers differ in a place only when one has a 1 there and the other has a 0. Any number with a 1 pairs with any number with a 0, so `ones × zeros` pairs differ in that place. Add that product over all places, and no pair is ever compared.

## Questions that lead there

1. Show `question`. In which places do 7 and 1 differ, and what is their distance?
2. Which operation gives a 1 exactly where two numbers differ?
3. How would you get the total with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 10,000 numbers?
5. The answer is the number of orange cells. We counted them by rows. What other way is there to count a table?
6. Look down one column only. When does a pair differ there? Show `one-place` with its two groups.
7. How many pairs take one number from each group? Now show the product.
8. If every number has a 1 in some place, how many pairs differ there?
9. Does one place's count depend on any other place? Show `place-by-place`, then step through it.
10. How many places do you need for numbers up to 10^9?

## Traps

- **Comparing everything with the first number.** Ask: "Which pairs never get looked at?" Let them run `first-compare-trap`.
- **Looking at too few places.** Ask how many binary digits a number up to 10^9 can have. Let them run `bit-twenty-set`.
- **Taking the zeros from the wrong total.** The zeros are the numbers without a 1, so subtract from the length of the list, not from the number of places. Ask how many numbers there are in one column.

## Prerequisites

- Binary digits, and reading one of them with a shift and `& 1`.
- What exclusive-or of two numbers gives.
- Counting the pairs in a list.
