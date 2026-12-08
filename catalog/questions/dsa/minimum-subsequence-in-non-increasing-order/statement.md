You are given a list of positive whole numbers, `nums`. Choose some of its numbers to keep. The kept numbers, in their original order, form a subsequence. The numbers you leave out are the rest.

A choice is good when the sum of the kept numbers is strictly greater than the sum of the numbers left out.

Return a good choice with as few numbers as possible. If several good choices have that same smallest size, return the one whose kept numbers have the largest total. List the kept numbers in non-increasing order, so the largest comes first.

## Constraints

- `1 <= nums.length <= 500`
- `1 <= nums[i] <= 100`
