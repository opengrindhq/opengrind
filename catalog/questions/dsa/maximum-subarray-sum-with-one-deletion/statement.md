You are given a list of integers, `arr`. They can be negative, zero or positive, and values can repeat.

A part is one or more values that sit next to each other in the list. Choose a part. You may then delete one value from it, as long as at least one value is left. You don't have to delete anything.

<figure data-figure="question"></figure>

Return the largest possible sum of the values that are left.

When every value is negative, the answer is negative too.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
