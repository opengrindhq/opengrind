## Wait, then travel

A vehicle at junction `i` that arrives at time `t` leaves at the first multiple of `periods[i]` that is at or after `t`. Call that time `leave`. It then reaches the other end of each road at `leave + w`. Arriving later never helps: a later arrival leaves at the same multiple or a later one, so every arrival time further on is no smaller. That lets us treat the earliest known arrival at each junction as final once it is the smallest one left.

## Relax until nothing changes

Keep the earliest known arrival for each junction, starting with 0 at `src`. Go over every road in both directions, and update the far junction whenever `leave + w` is smaller. Repeat full passes until one pass changes nothing. It is correct, because each pass can only lower times, but one pass can cost O(m) and there can be up to n passes: O(n * m) time, O(n) space.

## Search by earliest arrival

This is the same idea with an order. Keep a priority queue of (time, junction) pairs. Pop the smallest time. If that junction is the destination, that time is the answer. Otherwise compute `leave` and push each neighbour with `leave + w` if it improves that neighbour's best time. Each junction is settled once, and each road is looked at twice: O((n + m) log n) time, O(n + m) space.

## Walk through example 1

`periods = [3, 2, 1, 4]`, roads 0-1 (5), 1-2 (1), 2-3 (2), 0-3 (20). Pop junction 0 at time 0; it leaves at 0 and offers junction 1 at 5 and junction 3 at 20. Pop junction 1 at 5; its period 2 means it leaves at 6, so junction 2 is reached at 7. Pop junction 2 at 7; its period 1 means it leaves at once, so junction 3 is reached at 9, which beats 20. Pop junction 3 at 9: the answer is 9.
