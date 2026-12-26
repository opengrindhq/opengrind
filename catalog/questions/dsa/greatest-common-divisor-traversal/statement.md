You are given a list of positive integers, `nums`. Two positions in the list are linked when their values share a common factor greater than 1. One position can reach another by following one or more links in a row.

Return `true` if every position can reach every other position, and `false` otherwise.

The picture shows the second example. The values 4 and 2 are linked, but 9 and 25 have no links, so the answer is `false`.

<figure data-figure="question"></figure>

- A value of 1 has no factor greater than 1, so it is never linked, not even to another 1.
- Values can repeat. Equal values greater than 1 are linked.
- A list with one value is always `true`, because there is no other position to reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
