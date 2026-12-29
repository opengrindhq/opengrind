## Pattern

Dijkstra's algorithm with a time limit on each junction: take the earliest arrival, and accept a new one only if it is in time.

## Key insight

Arriving earlier never hurts, so the earliest arrival in time is the only one worth keeping. The limit must be checked on every arrival, before any route goes on from it. A check at the end is too late, because other times were already built on the bad one.

## Questions that lead there

1. Show `question`. When do you first arrive at junction 1? Is that in time?
2. In the same picture, junction 3 vanishes at 2. Which routes could reach it, and when?
3. If nothing vanished, how would you find the least time to every junction?
4. Now add the vanish times. What if you check them only at the end? Show `check-at-end`, then step through it.
5. Junction 1 came out right there. Why did junction 2 come out wrong?
6. So when must an arrival be checked?
7. You could reach a junction at 5 or at 8. Is there any reason to keep the 8?
8. Show `check-on-arrival` and take the first step. Why is the arrival at junction 2 refused? Is junction 2 out of reach for good?
9. Step through the rest. Why is the time you take out of the heap always final?
10. The last entry is crossed out. How does the code know it is old?

## Traps

- **Checking only at the end.** A route can pass through a junction that is gone. Let them run `trap-detour`.
- **Accepting an arrival at the exact vanish time.** The arrival must be strictly before it. Let them run `exact-arrival-blocked`.
- **Closing a junction after one refusal.** An earlier arrival by another road may still be in time. Let them run `example-4`.
- **Keeping the first arrival found.** A second road between the same junctions can be faster. Let them run `parallel-roads`.
- **Storing each road one way.** Roads work in both directions. Let them run `loop-back`.

## Prerequisites

- Graphs stored as lists of roads for each junction.
- A heap, which hands back its smallest item.
- Shortest paths with road lengths, at least the idea.
