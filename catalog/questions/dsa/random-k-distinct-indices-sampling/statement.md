Choose a count `k` at random from `low` to `high`, both included. Each count must be equally likely.

Then return `k` different indices from `0` to `11`, chosen at random. Every index not chosen yet must be equally likely to come next.

<figure data-figure="question"></figure>

- The indices can be in any order.
- When `k` is 0, return an empty list.
- Each call can give a different answer. The examples show one possible answer each.

The tests check that the length is between `low` and `high`, and that the indices are different and in range. They can't check that your choices are fair, so that part is up to you.

## Constraints

- `0 <= low <= high <= 12`
- Aim for about `O(k + 12)` time: each pick should cost constant work. The tests don't measure this.
