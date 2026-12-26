## Pattern

A greedy choice: settle the sign of the product first, then make its size as large as possible.

## Key insight

A positive score never makes the product smaller, so keep them all. The product ends above zero only when the count of negatives is even. If the count is odd, leave out the negative with the smallest size, because the product loses the least.

## Questions that lead there

1. Show `question`. If every score were positive, which ones would you take?
2. How many groups can you make from 3 scores? And from 13?
3. Show `every-group`, then step through it. Before each step, ask whether the product will be above or below zero.
4. At the last step the product is -18. What went wrong with taking everything?
5. Compare the groups of two: 18, 9 and 2. Which score did each one leave out?
6. So when the count of negatives is odd, which one should stay out, and why?
7. What does one zero do to a product?
8. Show `keep-and-multiply`, then step through it. At step 3, ask what the product would lose if -4 stayed out instead.
9. What would we lose by leaving out the largest size? Show `drop-largest`, then step through it.
10. What if the list has no positive and only one negative? Show `nothing-kept`, then step through it.
11. What is the answer when the list is a single negative score?

## Traps

- **Leaving out the largest size.** Ask: "What does the product lose when -9 stays out?" Let them run `three-negatives`: this gives 2, and the answer is 18.
- **Answering 0 for an empty group.** Ask: "Can the teacher pick no score at all?" Let them run `lone-negative`: the answer is -5.
- **Taking the zeros.** Ask what one zero does to the product. Let them run `example-2`: this gives 0, and the answer is 2.
- **A product in 32 bits.** Ask how large 13 scores of 9 can get. Let them run `all-nines`. Python and JavaScript have no trouble here, but a 32-bit integer in C++ or Java overflows.

## Prerequisites

- The sign of a product with several negative numbers in it.
- Sorting a list.
