You are given the ratings of some coders in an array `ratings`. Your job is to group them into pairs of similar ratings.

If the number of ratings is odd, no full pairing exists: return `[[-1]]`.

If the number is even, sort the ratings in increasing order and group consecutive values into pairs: the first two, then the next two, and so on. Return the pairs as a list of `[low, high]` lists, in the order they are formed.

## Constraints

- `1 <= ratings.length <= 100000`
- `-10^9 <= ratings[i] <= 10^9`
