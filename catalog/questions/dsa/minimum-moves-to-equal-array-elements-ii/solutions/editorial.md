## Try every number as the target

Every move changes one number by one, so making all the numbers equal to some value `t` costs the sum of `|x - t|` over all numbers `x`. The best `t` is always one of the numbers in the list, so trying each of them and keeping the smallest total is correct. With `n` numbers that is `n` totals of `n` terms each: O(n^2) time, O(1) space. It's correct, just too slow for 100,000 numbers.

## Sort, then aim for the middle value

Slide the target one step to the right, toward the bigger numbers. While more numbers sit to its right than to its left, that step lowers the total (and the same holds for a step left). So the best target is the value with as many numbers below it as above it: the middle value of the sorted list.

Take the example `[5, 5, 2, 8, 2, 9]`. Sorted, it is `2, 2, 5, 5, 8, 9`. The middle position is index 3, which holds 5. The distances to 5 are 3, 3, 0, 0, 3 and 4, a total of 13. Aiming at 4 instead costs 2, 2, 1, 1, 4 and 5, a total of 15.

Sorting takes O(n log n) time, and the sum after it is one pass: O(n) space for the sorted copy.
