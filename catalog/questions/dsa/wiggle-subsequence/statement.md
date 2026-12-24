A list zigzags when its steps go up, down, up, down, and so on. The first step may go either way. Each step must be strictly up or strictly down, so two equal values can't sit side by side. A single value counts as a zigzag of length 1.

You are given a list of integers `nums`. Drop any values you like, and keep the rest in their original order. Return the length of the longest zigzag you can leave.

The picture below shows the first example, with its values joined by a line.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
