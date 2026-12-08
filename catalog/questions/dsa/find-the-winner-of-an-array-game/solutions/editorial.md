## Simulate with array rotations

A direct way to solve the problem is to follow the game rules literally. Keep the numbers in a list. In each step, compare the first two values. The smaller value is removed from position 0 or 1 and appended to the back of the list, while the larger value remains at position 0. Track how many consecutive rounds the value at index 0 has won.

Each removal and append in an array shifts elements, taking `O(n)` time. Simulating rotations step by step takes `O(n^2)` time overall and `O(n)` space to store the array. A single linear scan is asymptotically faster.

## Track running champion and streak

Physical rotation is unnecessary. When two numbers face each other, the smaller number moves to the back. Since every number in the array is distinct, that loser can never beat the current winner if they meet again.

Therefore, we only need to scan through the array from left to right. Start with `winner = arr[0]` and a winning streak of 0. For each subsequent element:
- If the current champion is greater than the incoming element, the champion wins another match, so increment its streak by 1.
- If the incoming element is greater than the current champion, it dethrones the champion. It has won this match, so it becomes the new champion with a streak of 1.

If the streak reaches `k`, that champion is returned immediately.

If the scan reaches the end of the array without any number accumulating `k` consecutive wins, the reigning champion is the maximum element in the entire array. Because it is strictly greater than all other values, it will never lose any future round. We can simply return it.

Walkthrough on `[4, 1, 6, 2, 3]` with `k = 2`:
- Start with `winner = 4, streak = 0`.
- Compare with 1: 4 is greater, so `streak = 1`.
- Compare with 6: 6 is greater, so `winner = 6, streak = 1`.
- Compare with 2: 6 is greater, so `streak = 2`.
- Since `streak == k`, return 6.

This approach inspects each element at most once, running in `O(n)` time and `O(1)` space.
