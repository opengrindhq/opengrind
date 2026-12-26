XOR combines whole numbers one binary place at a time. For two numbers, a place holds a 1 when exactly one of them has a 1 there. So 5 XOR 1 is 4.

The XOR total of a list is the XOR of all its numbers. A list with one number has that number as its total. An empty list has total 0.

A subset of a list is any choice of its numbers, including none of them and all of them. Subsets are chosen by position. So two subsets with equal values from different positions count separately.

You are given a list of positive integers `nums`, which may contain repeats. Return the sum of the XOR totals of all its subsets.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 12`
- `1 <= nums[i] <= 20`
