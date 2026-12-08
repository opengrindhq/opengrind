## Pattern

Settle the array from left to right. Each choice is forced by the entry you are looking at, so you never need to revisit one.

## Key insight

An entry can only be changed by flips that start at most two places before it. When you reach an entry, the flips before it are already fixed, so the only choice left is whether to start a flip right there. If the entry is 0, that flip is the only way to fix it.

## Questions that lead there

1. Which operations can change the first entry? How many of them are there?
2. If the first entry is 0, do you have a choice? If it is 1, do you?
3. Once the first entry is settled, which operations can still change the second?
4. What happens to the final two entries? Can a window start there?
5. How many flips are chosen in total, and how many times is each entry looked at?
6. What does it mean when the scan finishes and an entry is still 0?

## Traps

- **Flipping partial windows at the end.** Ask: "Can a window cover an entry that does not exist?" Let them run `tail-trap`.
- **Reading the original values after a flip.** Ask: "Which entries did your last flip change?" Let them run `overlap-trap`.
- **Counting zeros.** Ask: "If the array were 1, 1, 0, 1, 1, does the number of zeros tell you the answer?" Let them run `zeros-spaced`.

## Prerequisites

- Arrays and a single left-to-right scan.
- XOR as a flip: flipping twice changes nothing.
- Checking an answer by reading back the final array.
