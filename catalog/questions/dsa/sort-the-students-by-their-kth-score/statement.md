A class has `m` students and sat `n` exams. You get a table `score` with `m` rows and `n` columns. Row `i` holds the scores of student `i`, and `score[i][j]` is what student `i` got on exam `j`. Every score in the table is different from every other score.

You also get a number `k`, the index of one exam (counting from 0). Sort the students from the highest score to the lowest score on exam `k`. Each student's row stays whole and unchanged. Only the order of the rows changes.

Return the table in its new order.

## Constraints

- `1 <= m, n <= 250`
- `1 <= score[i][j] <= 10^5`
- All scores in `score` are distinct.
- `0 <= k < n`
