## Pattern

Update only what an edit can reach, keep a count of every run length, and read the largest from a heap that drops old entries only when they reach the top.

## Key insight

One edit can change only the run it lands in and the runs beside it, three at most. Recount those, and the answer is the largest length that still has a run.

## Questions that lead there

1. Show `question`. After the first edit, what is the longest run?
2. How would you answer every edit with no cleverness at all? Show `full-read`, then step through it.
3. How many letters does that read for 100,000 letters and 100,000 edits? How many of them changed?
4. When one letter changes, which runs can change length? How many is that at most?
5. What are all the things the new letter can do to those runs? Show `near-runs`, then step through it.
6. A run may be very long. What could you store so you find its two ends without walking along it?
7. Those stored run starts are mostly zeros when runs are long. How could a search jump over a stretch with none?
8. Say the longest run breaks. Where does the next longest come from?
9. What if you knew how many runs have each length? How would you find the largest length quickly?
10. A length that lost its last run may sit deep in the heap. When does it have to go? Show `longest-on-top`, then step through it.

## Traps

- **Never lowering the best.** Ask what happens when an edit lands inside the longest run. Let them run `shrinking-best`: the answer is 2, not 3.
- **Fixing only the left side.** An edit also decides whether a run starts one place to its right. Let them run `merge-two-runs`: the answer is 5, not 3.
- **Trusting the top of the heap.** Its length may have no run left. Let them run `shrinking-best` with the count check taken out.
- **Recounting too few runs.** Taking out only the run that holds the edit misses the ones beside it. Let them run `two-blocks`: the second answer is 3, not 4.
- **Starting each edit from the first string.** The edits add up. Let them run `alternating-letters`.

## Prerequisites

- Counting runs of equal letters in one pass.
- A heap: push, read the top, and remove the top.
- Arrays used as counters.
