You receive a list of integers, `nums`, indexed from 0. An index `i` is a match when the remainder of `i` divided by 10 equals `nums[i]`. That remainder is also written `i mod 10`.

<figure data-figure="question"></figure>

Return the smallest matching index. If no index matches, return `-1`.

The values can be in any order and can repeat.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 9`
