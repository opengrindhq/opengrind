There are `n` people. Each person is either good or bad. A good person always tells the truth. A bad person may tell the truth or may lie, so the statements of a bad person prove nothing.

Person `i` makes a statement about each other person `j` in `statements[i][j]`:

- `0` means person `i` says person `j` is bad.
- `1` means person `i` says person `j` is good.
- `2` means person `i` makes no statement about person `j`.

Nobody makes a statement about themselves, so `statements[i][i]` is always `2`.

Return the largest number of people who can be good at the same time. A group can be good together when every statement made by a person in that group is true, with the people in the group good and everyone else bad.

## Constraints

- `n == statements.length == statements[i].length`
- `2 <= n <= 15`
- `statements[i][j]` is `0`, `1` or `2`
- `statements[i][i] == 2`
