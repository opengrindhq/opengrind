# Remove One Element to Make the Array Strictly Increasing

Read the list from the left until it fails to rise. The first place where a number is not bigger than the one before it is the only place that needs fixing for now.

## Try every removal

Delete each number in turn, and check whether what is left rises at every step. If any deletion passes, the answer is true. This is simple and correct. Each check takes O(n) time and there are n deletions, so the time is O(n^2) and the space is O(n) for the copy. With at most 1000 numbers this is fast enough, but it repeats most of the work.

## Test the two numbers at the first break (optimal)

Find the first place where nums[i - 1] is not less than nums[i]. Any deletion outside that pair leaves the two numbers side by side, so the break stays. That means the deletion must be one of the pair. Check both choices, each with one pass that skips the chosen index and confirms the rest rises. If either passes, the answer is true.

Finding the break takes one pass, and each check takes one more, so the time is O(n). The checks only compare neighbours, so the extra space is O(1).

## Walk through

Take 3, 4, 9, 5, 6. The first break is between index 2 and index 3, where 9 is not less than 5. Deleting the 9 leaves 3, 4, 5, 6, which rises at every step, so the answer is true. The other choice, deleting the 5, leaves 3, 4, 9, 6, which still falls at the end. One good choice is enough.
