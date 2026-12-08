## Count matching intervals

Each student `i` begins studying at `start_time[i]` and finishes at `end_time[i]`. Because both endpoints are inclusive, student `i` is busy at `query_time` if and only if:

`start_time[i] <= query_time <= end_time[i]`

Because each student's schedule is completely independent of the others, we iterate through all students, evaluate this condition for each one, and count how many evaluate to true.

On the first example, with `start_time = [2, 5, 10]`, `end_time = [8, 9, 12]`, and `query_time = 6`:

| Student | Start | End | `Start <= 6 <= End`? | Busy? | Running count |
|---|---|---|---|---|---|
| 0 | 2 | 8 | Yes (`2 <= 6 <= 8`) | Yes | 1 |
| 1 | 5 | 9 | Yes (`5 <= 6 <= 9`) | Yes | 2 |
| 2 | 10 | 12 | No (`6 < 10`) | No | 2 |

Two students are studying at minute 6.

### Complexity

- **Time:** `O(n)`, where `n` is the number of students. We inspect each student once and do a constant number of comparisons.
- **Space:** `O(1)` auxiliary space, needing only a single counter variable.
