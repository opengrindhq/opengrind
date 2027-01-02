You are given an array `nums` of distinct integers and an integer `k`. The partner of an element is that element XOR `k`.

XOR works on binary digits. The result has a 1 in each place where the two numbers differ, and a 0 where they are the same. For example, `4 XOR 3` is 7, since `100` and `011` differ in all three places.

<figure data-figure="question"></figure>

Exactly one element has a partner that is not in `nums`. Return that element, not its partner.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
- All values in `nums` are distinct.
- Exactly one element has a missing partner.
