## Compare every pair

For each number, go through the whole list and count the numbers that are strictly smaller. A number is never smaller than itself, so it can be included in the scan without harm. Each answer takes one pass over the list, and there are as many passes as there are numbers: O(n^2) time, O(n) space for the answers. With at most 500 numbers that is at most 250,000 comparisons, so it is fast enough at these limits. It is still more work than the question needs.

## Count each value, then add up the smaller counts

Every number is a whole number from 0 to 100. Count how many times each value appears. Then walk through the values from 0 upward, keeping a running total. Before adding a value's own count, the running total is how many numbers are below that value. Store it, and every number with that value gets it as its answer.

On `nums = [5, 3, 5, 0]`, the counts are 1 zero, 1 three and 2 fives. The running total before each value is 0 for the zero, 1 for the three and 2 for the fives. So the answers are `[2, 1, 2, 0]`.

Counting takes one pass over the list. The walk over the values is a fixed 101 steps. Total: O(n) time, O(n) space for the answers.
