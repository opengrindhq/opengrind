## Pattern

Two pointers from opposite ends of a sorted list, counting many pairs at each step. A count over a range is the difference of two counts, each with one limit.

## Key insight

In sorted order, if the smallest number fits within the limit with its largest partner, it fits with every partner. If the largest number is too big with its smallest partner, it is too big with every partner. So one sum finishes one number.

## Questions that lead there

1. Show `question`. What makes a pair fair, and do the two bounds themselves count?
2. How would you count the fair pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many sums is that for 100,000 numbers?
4. Look at the green and orange cells together. What one test do they all pass?
5. So if you could count the pairs up to any one limit, how would you get the fair ones?
6. Does the order of the list change the count? What would you gain by sorting it?
7. The smallest number and the largest add up to no more than the limit. What about the smallest number's other partners?
8. Now they add up to more than the limit. What about the largest number's other partners?
9. Show `two-walks`, then step through it. Before each step, ask which number is finished.
10. In the second walk, why is the limit one less than lower?

## Traps

- **Counting only up to the upper bound.** Ask what happens to a pair whose sum is below lower. Let them run `lower-bound-matters`.
- **Leaving out a sum of exactly upper.** Ask whether that pair is fair. Let them run `upper-bound-exact`.
- **Taking away the pairs up to lower, not up to one less.** Ask about a pair whose sum is exactly lower. Let them run `two-numbers-in`.
- **Counting hi − lo + 1 pairs.** Ask who the extra partner is: the number itself. Let them run `example-2`.
- **Keeping the count in 32 bits.** In C++ or Java, ask how many pairs 100,000 equal numbers make. Let them run `large-all-equal`.

## Prerequisites

- Sorting a list, and what it costs.
- Moving two positions toward each other in one loop.
