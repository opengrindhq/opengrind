You are given a list of whole numbers and a whole number `K`. Form pairs from positions in the list. Two positions can be paired only if their values differ by less than `K`, that is, the absolute difference is strictly less than `K`. A position can be in at most one pair.

Return the largest possible total of all the values used in pairs. Values you leave out add nothing. If no pair can be formed, return 0.

## Constraints
- `1 <= arr.length <= 3000`
- `1 <= arr[i] <= 1000`
- `1 <= K <= 999`
