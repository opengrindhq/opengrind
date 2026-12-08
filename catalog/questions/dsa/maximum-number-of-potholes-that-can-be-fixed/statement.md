A road is a string of `x` and `.` characters. Each `x` is a pothole and each `.` is smooth road. Given the road and a repair budget, find the most potholes you can repair within the budget.

Repairing a block of `n` potholes that are next to each other costs `n + 1`. A block can cover a whole run of potholes or only part of one. Runs separated by smooth road are handled independently.

Return the largest number of potholes you can repair without spending more than the budget.

## Constraints

- `1 <= road.length <= 10^5`
- `road` contains only `x` and `.`
- `1 <= budget <= 10^9`
