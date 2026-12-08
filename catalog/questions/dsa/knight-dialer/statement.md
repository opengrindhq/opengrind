A phone keypad has the digits 0 to 9 in a grid. The rows hold 1, 2, 3, then 4, 5, 6, then 7, 8, 9, and the digit 0 sits alone below 8. The two bottom corners of the grid hold nothing.

A chess knight stands on one digit and jumps in an L shape: two squares in one direction and one square across. Every jump must land on a digit, never on an empty corner. The knight may start on any digit, including 5.

A dialed number is the sequence of digits the knight stands on, starting with the first digit. It may begin with 0. Given `n`, place the knight on any digit, then make `n - 1` jumps. Count the different dialed numbers of length `n` that can result. Return the count modulo 10^9 + 7.

## Constraints

- `1 <= n <= 5000`
