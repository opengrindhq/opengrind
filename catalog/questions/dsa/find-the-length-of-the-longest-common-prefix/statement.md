You are given two lists of positive integers, `arr1` and `arr2`.

A prefix of a number is what its first one or more digits spell. So 1, 12, 123 and 1234 are the prefixes of 1234, but 23 is not one.

Pick any number from `arr1` and any number from `arr2`. The common prefix of this pair is the longest number that is a prefix of both. Its length is how many digits it has. Two numbers from the same list never form a pair.

Return the largest length of a common prefix over all pairs. If no pair shares its first digit, return 0.

The picture shows the first example.

<figure data-figure="question"></figure>

The two lists can have different lengths, and a number can appear more than once.

## Constraints

- `1 <= arr1.length, arr2.length <= 5 * 10^4`
- `1 <= arr1[i], arr2[i] <= 10^8`
