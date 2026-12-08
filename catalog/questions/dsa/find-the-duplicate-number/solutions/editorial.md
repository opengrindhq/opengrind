## Halve the range of values and count

The values are between 1 and n, so look at the middle value `mid`. Count how many numbers are at most `mid`. The values 1 to `mid` can hold only `mid` distinct numbers. If the count is more than `mid`, some value in that range is repeated, so the answer is `mid` or below. Otherwise the answer is above `mid`. Keep halving the range until one value is left. Each round scans the list once, and there are about log n rounds: O(n log n) time, O(1) space.

## Walk the jumps

Treat each position as a pointer. Position `i` points to position `nums[i]`. Start at position 0 and follow the pointers. Two positions hold the same value, so two pointers lead to the same position. Once the walk reaches that position, it goes round a loop forever. The first position reached twice is the entrance to the loop, and it is the repeated value.

Use a slow walker (one pointer per step) and a fast walker (two per step). They must meet somewhere on the loop. Then move one walker back to 0 and step both walkers one at a time. They meet again at the entrance.

Take `nums = [4, 1, 4, 3, 2]`. The walk from 0 goes 0 → 4 → 2 → 4 → 2 and so on. The loop starts at 4, so the answer is 4.

| Step | Slow | Fast | Note |
|---|---|---|---|
| 1 | 4 | 2 | not equal |
| 2 | 2 | 2 | they meet |
| restart | 0 | 2 | slow goes back to 0 |
| 3 | 4 | 4 | they meet at the entrance: answer 4 |

This takes O(n) time and O(1) space. The list is never changed.
