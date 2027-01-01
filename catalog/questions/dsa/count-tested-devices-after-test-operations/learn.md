## Pattern

A single pass with a running counter that stands for every change made so far.

## Key insight

Every test takes the same one percent from all the devices still ahead. So one number, the tests run so far, says how much each has lost. A device is tested when its starting battery is above that number.

## Questions that lead there

1. Show `question`. Which devices get tested here, and which one starts with battery but is skipped?
2. How would you act out the rules with no cleverness at all? Show `drain-later`, then step through it.
3. Look at the tinted cells. How many batteries does one test have to go through?
4. In one tinted row, does any device lose more than another? What about one already at zero?
5. So when the scan reaches a device, what single number tells you how much it has lost?
6. How do you decide from its starting battery and that number? Show `shared-drain`, then step through it.
7. More rows can be shaded than a device had boxes. What is its real battery then, and does the extra matter?
8. What happens to the shading when a device is skipped?

## Traps

- **Counting every device that starts above zero.** Ask what the first test does to the others. Let them run `naive-count-trap`.
- **Testing a device that is level with the count.** Ask how much is left when the start equals the tests run. Let them run `pairs-drain`.
- **Raising the count for a skipped device,** or subtracting the position instead. Ask what a skip drains. Let them run `zero-gaps`.
- **Letting batteries go below zero in the acted-out version,** then checking only for "not zero". Let them run `example-1`.

## Prerequisites

- Lists and a single pass over them.
- Updating a count inside a loop.
