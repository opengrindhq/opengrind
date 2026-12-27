You are given a list `meetings`. Meeting `i` starts at `meetings[i][0]` and ends at `meetings[i][1]`.

Two meetings **conflict** when they overlap for more than zero time. If one ends at the exact moment the other starts, they don't conflict.

<figure data-figure="question"></figure>

For each meeting, find one other meeting it conflicts with. Return a list where item `i` is the index of that meeting, counting from 0, or -1 if meeting `i` conflicts with none.

When a meeting conflicts with several others, any one of them is accepted.

The meetings come in any order, and two of them may have the same times.

## Constraints

- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `0 <= meetings[i][0] < meetings[i][1] <= 10^9`
