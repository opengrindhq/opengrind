You are given a matrix `mat` with M rows and N columns. It holds only 0 and 1. Row i stands for student i and column j stands for job j. `mat[i][j]` is 1 when student i is interested in job j, and 0 when not.

Give each student at most one job, and give each job to at most one student. A student can only get a job they are interested in. Every job a student likes is equally good for them.

Return the largest number of students who can be given a job under these rules.

## Constraints

- `1 <= M, N <= 200`
- Each `mat[i][j]` is 0 or 1.
