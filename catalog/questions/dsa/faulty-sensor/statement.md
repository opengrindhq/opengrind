Two sensors record the same signal, one integer reading per time step. Their readings are the lists `sensor1` and `sensor2`, which have the same length. At most one sensor is faulty.

A faulty sensor drops one reading, which can be any one of them. Every reading after the dropped one moves one position to the left. The last position then holds an arbitrary value, which may equal any reading.

<figure data-figure="question"></figure>

A sensor could be the faulty one when dropping one reading from the other list explains all of its readings except the last.

Return `1` if only sensor 1 could be the faulty one, and `2` if only sensor 2 could be. Return `-1` if both could be, or if neither could.

## Constraints

- `2 <= sensor1.length == sensor2.length <= 10^5`
- `-10^9 <= sensor1[i], sensor2[i] <= 10^9`
