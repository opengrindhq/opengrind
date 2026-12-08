## Pattern

Matching repeat rains to dry days. Each repeat rain needs one dry day in a window, and no two rains may share a day.

## Key insight

A lake that rains again must be emptied between its two rains, so the gap since its last rain is the only place its dry day can go. Handle the repeat rains in day order and give each the earliest free dry day in its gap. That leaves the later dry days free for the later rains.

## Questions that lead there

1. Which days could empty a lake before its next rain? Describe the window for one repeat rain.
2. If you only care about avoiding floods, does it matter which full lake you dry on a dry day? What decides it?
3. Two repeat rains both fit a single dry day. What happens? Compare the count of dry days with the count of repeat rains.
4. For one repeat rain, which dry day is the least harmful to give it?
5. Once you give a dry day away, what must you remember so that no other rain takes it?
6. How would you find the first unclaimed dry day after a given day quickly?

## Traps

- **Drying the lowest-numbered full lake.** Ask: "Does the lake's number tell you when it rains again?" Let them run `trap-lowest-lake`.
- **Drying the lake that was filled last.** Ask: "Which full lake does the next rain need emptied soonest?" Let them run `trap-latest-lake`.
- **Counting dry days against repeat rains only.** Ask whether every dry day comes before the rain that needs it. Let them run `dry-before-rain`.
- **Letting one dry day serve two repeat rains.** Ask: "Can the same dry day empty two lakes?" Let them run `crossed-windows`.

## Prerequisites

- Arrays and a single pass over them.
- A dictionary that remembers the last index of each key.
- Binary search over a sorted list.
