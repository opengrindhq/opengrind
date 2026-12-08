A class has `n` students, numbered from `0` to `n - 1`. A teacher gives each student a problem in turn, starting with student `0`, then student `1`, and so on up to student `n - 1`. When the last student has had a turn, the teacher starts again from student `0`.

The class starts with `k` pieces of chalk. When it is student `i`'s turn, they use `chalk[i]` pieces to solve the problem. If the pieces left are fewer than `chalk[i]`, then student `i` has to stop and replace the chalk. Nothing else happens after that.

Return the index of the student who has to replace the chalk.

## Constraints

- `n == chalk.length`
- `1 <= n <= 10^5`
- `1 <= chalk[i] <= 10^5`
- `1 <= k <= 10^9`
