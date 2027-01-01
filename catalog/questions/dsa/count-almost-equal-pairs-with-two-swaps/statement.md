You get an array of positive integers `nums`. Two of them are almost equal when you can make them equal by swapping digits. Each of the two numbers may make at most one swap, so a pair uses at most two swaps in total.

A swap exchanges two digits of one number. It may bring a zero to the front, and the result is still read as a plain number: `021` is 21.

Count the pairs of positions `i < j` where `nums[i]` and `nums[j]` are almost equal. Values can repeat, and every pair of positions counts on its own. If no pair is almost equal, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 5000`
- `1 <= nums[i] < 10^7`
