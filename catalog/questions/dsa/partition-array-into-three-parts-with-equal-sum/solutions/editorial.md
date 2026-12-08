## Cut at each third of the total

Three equal parts that cover the array must each sum to one third of the total. So first check that the total divides by 3. If it doesn't, the answer is false.

Otherwise, walk from the left and keep a running sum. The first cut can be made at the earliest point where the running sum equals the target. Any valid split could make its first cut at that point or later, and the earliest cut leaves the most room for the rest. So when the running sum hits the target, count a cut and start a new running sum.

Stop before the last element, because the third part must be non-empty. If two cuts were made, the leftover elements after the second cut sum to the target too, since the total is three times the target. So the answer is true when there are two cuts.

On `arr = [1, 2, 3, 0, 3]`, the total is 9 and the target is 3. Walking through the first four elements:

| Element | Running sum | Action |
|---|---|---|
| 1 | 1 | none |
| 2 | 3 | cut, reset to 0 |
| 3 | 3 | cut, reset to 0 |
| 0 | 0 | none |

Two cuts were made, so the answer is true. The parts are `[1, 2]`, `[3]` and `[0, 3]`.

The loop makes one pass with a constant amount of extra work per element. That is O(n) time and O(1) space.
