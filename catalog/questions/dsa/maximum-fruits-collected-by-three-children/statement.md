A square dungeon has `n` rows and `n` columns of rooms. `fruits[i][j]` is the amount of fruit in the room at row `i`, column `j`.

Three children start in three different corners: the top-left, the top-right and the bottom-left. Each takes exactly `n - 1` steps and must finish in the bottom-right room. Each child's steps are:

- the top-left child moves one row down and one column right, one row down, or one column right;
- the top-right child moves one row down and one column left, one row down, or one row down and one column right;
- the bottom-left child moves one row up and one column right, one column right, or one row down and one column right.

A child collects all the fruit in every room it enters, including its starting room. When more than one child enters a room, that room's fruit is counted only once, and the room is empty afterwards.

Return the most fruit the three children can collect together.

## Constraints

- `2 <= n == fruits.length == fruits[i].length <= 1000`
- `0 <= fruits[i][j] <= 1000`
