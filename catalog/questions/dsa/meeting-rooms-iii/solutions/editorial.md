## Sweep meetings by start time

Handle the meetings in order of their original start. Two pools track the rooms: free rooms, kept by number, and busy rooms, kept by the time they finish.

For each meeting, first move every busy room that has finished by its start into the free pool. If any room is free, the meeting takes the lowest-numbered one and runs for its full length.

If every room is busy, the meeting waits. The room that finishes first takes it. The meeting keeps its length, so it runs from that finish time until the finish time plus its length, and the room goes back into the busy pool with that new finish time.

When every meeting is placed, count the meetings each room hosted and return the room with the highest count. On a tie, the lowest number wins.

Each meeting causes a few heap operations, and the sort at the start costs O(m log m). The whole sweep is O(m log m + m log n) time and O(n + m) space.

On the first example, `n = 2` and `[[0,3],[1,4],[2,5],[6,8]]`:

| Meeting | Start | Free rooms at the start | Room | Runs |
|---|---|---|---|---|
| [0, 3] | 0 | 0, 1 | 0 | [0, 3) |
| [1, 4] | 1 | 1 | 1 | [1, 4) |
| [2, 5] | 2 | none (room 0 frees at 3) | 0 | [3, 6) |
| [6, 8] | 6 | 0, 1 | 0 | [6, 8) |

Room 0 hosts three meetings and room 1 hosts one, so the answer is 0.
