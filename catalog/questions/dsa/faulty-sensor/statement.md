Two sensors each report one integer reading per time step, as the lists `sensor1` and `sensor2`. Both lists have the same length. The true readings are the same for both sensors, and at most one sensor is faulty.

A faulty sensor drops one reading. Every reading after the dropped one moves one position to the left, and the last position holds an arbitrary value.

Let `n` be the common length. Sensor 1 could be the faulty one when some drop position `k` (from 0 to `n - 1`) exists such that `sensor1[i] == sensor2[i]` for every `i < k`, and `sensor1[i] == sensor2[i + 1]` for every `k <= i <= n - 2`. The last reading of the faulty sensor can be any value, even one equal to the dropped reading, so it is never compared. Sensor 2 could be the faulty one under the same rule with the two lists swapped.

Return 1 if only sensor 1 could be the faulty one, 2 if only sensor 2 could be, and -1 otherwise (when neither could be faulty, or both could).

## Constraints

- `2 <= sensor1.length == sensor2.length <= 10^5`
- `-10^9 <= sensor1[i], sensor2[i] <= 10^9`
