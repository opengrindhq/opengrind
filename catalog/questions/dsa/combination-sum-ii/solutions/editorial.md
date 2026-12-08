## Try every set, then remove repeats

Pick candidates one at a time, keeping track of what is still needed to reach the target. Every set that reaches zero is an answer. Collect them in a set, so repeats disappear at the end.

This is correct, but it is slow. With 100 candidates, each one can be in or out of a set, and equal candidates make the same set many ways. The time grows as 2 to the power of the number of candidates.

## Sort, then skip equal values at the same point

Sort the candidates first. Then search from a starting index, picking each candidate once and moving the starting index past it. Two equal values next to each other at the same point give the same answers, so only the first of them is tried there. A later copy can still be used further down, on a deeper point of the same search. Once a candidate is larger than what is still needed, every later one is larger too, so the walk stops.

On `candidates = [5, 1, 5, 2, 9]` with target 10, the sorted list is `[1, 2, 5, 5, 9]`:

| Start with | Still needed | Next picks | Result |
|---|---|---|---|
| 1 | 9 | 9 reaches zero; 2 and 5 lead nowhere | `[1, 9]` |
| 2 | 8 | 5 leaves 3 and nothing fits; 9 is too large | none |
| 5 | 5 | the second 5, which is allowed here | `[5, 5]` |
| 5 (second) | | skipped: it equals the 5 before it at this same point | none |
| 9 | 1 | nothing fits | none |

The answer is `[[1, 9], [5, 5]]`.

The time is O(n · 2^n) in the worst case, but the target cuts most branches short. The space is O(n) for the current set and the recursion.
