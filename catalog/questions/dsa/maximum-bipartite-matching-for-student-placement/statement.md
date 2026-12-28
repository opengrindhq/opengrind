You are given a matrix `mat` of 0s and 1s, with M rows and N columns. Row `i` is student `i`, and column `j` is job `j`. `mat[i][j]` is 1 when student `i` likes job `j`, and 0 when they don't.

Each student can get at most one job, and only a job they like. Each job can go to at most one student.

Return the largest number of students who can have a job at the same time.

<figure data-figure="question"></figure>

## Constraints

- `1 <= M, N <= 200`
- Each `mat[i][j]` is 0 or 1.
