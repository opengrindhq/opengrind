You are given a list of integers `nums`. In one move, pick three neighbouring values that form an arithmetic progression, and delete all three. Three values form one when the middle value is exactly halfway between the other two, so three equal values count.

The gap then closes, and the values on its two sides become neighbours. You can make any number of moves, in any order.

<figure data-figure="question"></figure>

Return the smallest length the list can be left with.

## Constraints

- `1 <= nums.length <= 100`
- `-10^4 <= nums[i] <= 10^4`
