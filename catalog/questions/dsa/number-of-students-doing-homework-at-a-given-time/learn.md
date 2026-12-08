## Pattern

Linear scan checking independent interval containment.

## Key insight

Each student's study period is completely independent of every other student's. A student is actively doing homework at `query_time` if and only if `start_time[i] <= query_time` and `query_time <= end_time[i]`. A single pass counting how many intervals cover the query time solves the problem.

## Questions that lead there

1. Does student A studying at a certain time affect whether student B is studying?
2. If you only had one student with start time `S` and finish time `E`, how would you check whether they are working at minute `Q`?
3. Are the boundary minutes `S` and `E` included or excluded?
4. How can you extend this condition to all students in the list?

## Traps

- **Strict inequality instead of inclusive:** The start and end minutes are both included in the study session. Using `<` instead of `<=` misses students who just started or are just finishing, as in `exact-start-boundary` and `exact-end-boundary`.
- **Ignoring the start time:** Checking only that `query_time <= end_time[i]` fails for students whose session has not started yet, as in `has-not-started-trap`.

## Prerequisites

- Iterating over parallel arrays with a single loop.
- Range inclusion checks with compound comparison.
