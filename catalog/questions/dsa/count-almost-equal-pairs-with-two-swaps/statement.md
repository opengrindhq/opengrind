You get an array of positive integers `nums`. Two of them are almost equal when you can make them equal with at most two swaps in total. Both swaps may be on the same number, or there may be one on each.

A swap exchanges two digits of one number. It may bring zeros to the front, and the result is still read as a plain number. So 1200 and 12 are almost equal: 1200 becomes `0210`, then `0012`, which is 12.

Count the pairs of positions `i < j` where `nums[i]` and `nums[j]` are almost equal. Values can repeat, and every pair of positions counts on its own. If no pair is almost equal, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 5000`
- `1 <= nums[i] < 10^7`
