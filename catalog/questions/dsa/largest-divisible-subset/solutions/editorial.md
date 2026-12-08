## Try every subset

Look at every subset of the numbers. Keep the ones in which every pair divides one another, and return the largest. This is correct, but a set of n numbers has 2^n subsets, so it only works for a handful of numbers. With 1,000 numbers it never finishes.

## Sort, then extend the best chain

Sort the numbers first. Once sorted, a number can only be divided by smaller numbers, so a valid set is a chain: each number divides the next one up. If a divides b and b divides c, then a divides c, so checking neighbors in the chain is enough.

For each number, find the longest chain of smaller numbers that ends at a number dividing it, and add one. Keep the length and the number that came just before it. Afterwards, pick the number whose chain is longest and follow the saved links back to rebuild the set. This takes O(n²) time and O(n) space.

Walk through `nums = [3, 5, 10, 20]`. Sorted, they stay the same. The sizes start as 1 each. The value 5 cannot extend 3, so its size stays 1. The value 10 is divisible by 5, so its size becomes 2, linked to 5. The value 20 is divisible by 10, so its size becomes 3, linked to 10. The value 3 divides none of the others, so it only ever makes a chain of one. The best chain is 5, 10, 20, with size 3.
