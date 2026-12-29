## Pattern

One pass with a running maximum, compared with the number of steps taken.

## Key insight

After step i, exactly i different bits are on. If the highest of them is bit i, they can only be bits 1 to i, with no gap. If the highest is past i, that bit is on too early and the row isn't lined up.

## Questions that lead there

1. Show `question`. Why is the row after step 1 not lined up, and why is the row after step 2?
2. How would you check one step with no cleverness? Show `rescan`, then step through it.
3. After step 4 the code reads only bits 1 to 4. Why doesn't it need to look further right?
4. Look down the first column of `rescan`. What work is being repeated?
5. Without reading the row, how many bits are on after step i?
6. Show `no-room` at its first stage. Two bits are on and the highest is bit 3. How do you know there is a gap?
7. Now show the second stage. Three bits are on and the highest is still bit 3. Where could a gap be?
8. So which one number do you need to keep, and how does a new bit change it?
9. Show `walk`, then step through it. At step 2, bit 2 lights up in its own place. Why doesn't the step count?
10. Can the highest position ever be smaller than the step number?

## Traps

- **Checking only the new bit.** Ask: "The newest bit is number 1. Can the row be lined up now?" Let them run `newest-trap`, then step through the picture own-place.
- **Comparing before taking the new bit.** Ask what the highest position is when step 1 is checked. Let them run `six-ascending`.
- **Numbering the steps from zero.** After the first flip one bit is on, so the step number must be 1. Let them run `single-bit`.
- **Leaving out the last step.** Every bit is on then, so it always counts. Let them run `six-descending`.

## Prerequisites

- Walking a list while keeping the largest value so far.
- Counting positions from 1 when the list is indexed from 0.
