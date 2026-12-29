There are `n` people, numbered from `0`. Each person is either good or bad. A good person always tells the truth. A bad person may tell the truth or may lie.

`statements[i][j]` is what person `i` says about person `j`:

- `0`: person `i` says person `j` is bad.
- `1`: person `i` says person `j` is good.
- `2`: person `i` says nothing about person `j`.

Nobody says anything about themselves, so `statements[i][i]` is always `2`. The picture below shows the first example.

<figure data-figure="question"></figure>

Choose a group of people to be good, and let everyone else be bad. The group is possible when everything its members say is true. Return the size of the largest possible group. If nobody can be good, return `0`.

## Constraints

- `n == statements.length == statements[i].length`
- `2 <= n <= 15`
- `statements[i][j]` is `0`, `1` or `2`
- `statements[i][i] == 2`
