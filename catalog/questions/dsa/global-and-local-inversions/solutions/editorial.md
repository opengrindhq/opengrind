## Count both kinds of inversion

Count every pair of positions `i < j` with `nums[i] > nums[j]`. That is the number of global inversions. Then count the positions `i` where `nums[i] > nums[i + 1]`, the local ones. Return whether the two totals match. This is correct and easy to check, but comparing every pair of positions takes O(n²) time, which is about 5 billion comparisons for 100,000 values. The extra space is O(1).

## Check each value against the largest before it

Every local inversion is also a global one, so the local count can never be bigger. The two counts match only when no global inversion is left over: no pair of positions a step or more apart is out of order.

Walk the array and keep the largest value seen so far. Say the largest value so far is `M`. If `M` is bigger than the value two places after the current spot, then `M` and that later value form a global inversion that is not a local one. So return `false`. If no such value ever appears, every global inversion is local, and the answer is `true`.

On the example `nums = [2, 0, 1, 3]`, the walk starts with the largest value 2 at position 0. The value two places ahead is 1, and 2 is bigger, so the answer is `false`. The pair 2 and 1 is a global inversion that is not local, and the counts are 2 and 1.

The walk looks at each value once, so the time is O(n) and the space is O(1).
