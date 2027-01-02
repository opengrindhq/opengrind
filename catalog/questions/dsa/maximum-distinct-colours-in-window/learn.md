## Pattern

A sliding window of fixed size, with a hash map that counts how many balls of each colour are inside.

## Key insight

One repaint adds one colour when some colour in the run repeats, and nothing when all `k` balls differ. So a run can show the smaller of `k` and its number of different colours plus one. Neighbouring runs share all but two balls, so that number is cheap to keep.

## Questions that lead there

1. Show `question`. In the first run, which ball would you repaint, and why that one?
2. How many colours does that run show before the repaint, and after it?
3. What would a repaint do in a run where every ball has its own colour?
4. Show `every-run`, then step through it. When does an orange slot appear, and when is there no room for one?
5. So how do you get a run's best from its number of different colours and `k`?
6. Look at the grid. How much of each row was already read for the row above?
7. When the run moves one place, which balls change?
8. What must you remember about each colour, so that you know if it is still inside when one ball leaves? Show `moving-run`, then step through it.
9. What should happen to an entry whose count reaches 0? Show `stale-entry` after they answer.

## Traps

- **Forgetting the repaint.** Ask: "If two balls share a colour, what could one repaint add?" Let them run `repaint-needed`.
- **Going above the limit.** Adding one to every run is too much when all its balls differ. Let them run `example-3`, where a single ball would show two colours.
- **Keeping an entry at 0.** A colour that has left is still counted. Let them run `last-copy-leaves`. The other tests pass with this mistake.

## Prerequisites

- Arrays and a single pass over them.
- Hash maps: adding to a count, reading it and removing an entry.
