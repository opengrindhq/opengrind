Given a list of integers `nums`, build two strings of `0`s and `1`s. Each string has one character for every position of `nums`.

- In the first string, character `i` is `1` if the value `nums[i]` appears again at some position after `i`, and `0` if it doesn't.
- In the second string, character `i` is `1` if the value `nums[i]` appears at some position before `i`, and `0` if it doesn't.

<figure data-figure="question"></figure>

Return a list holding the first string, then the second.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
