There are `n` dominoes standing upright in a line. At the start, some of them are pushed: `L` means a domino is pushed to the left, `R` means it is pushed to the right, and `.` means it is not pushed.

Every second, a falling domino knocks over the standing domino beside it in the direction it is falling. A standing domino that is pushed from both sides in the same second stays standing, because the two pushes cancel out. A domino that was pushed at the start keeps its direction. A domino that has already fallen, or is falling, adds no extra push to the ones around it.

Return the final state of every domino once nothing else falls: `L` or `R` for each domino that fell, and `.` for each one still standing.

## Constraints

- `1 <= dominoes.length <= 10^5`
- `dominoes[i]` is `'L'`, `'R'` or `'.'`
