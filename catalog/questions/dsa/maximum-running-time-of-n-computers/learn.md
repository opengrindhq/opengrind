## Pattern

Test one length of run with a quick sum, then binary search over the lengths, because a run that works also works when it is stopped early.

## Key insight

In a run of T minutes a battery can give at most T, since it runs one computer at a time. So count each battery as the smaller of its charge and T. If those add up to at least n × T, a schedule always exists. If T fails, every longer time fails too, so one test settles a whole side of the range.

## Questions that lead there

1. Show `question`. What has to be true in every minute of the run?
2. All the charge shared evenly gives 7 minutes each. Why might 7 still be too long?
3. In a run of 7 minutes, how much can the 10-minute battery give? Show `even-share` and step through it.
4. So how do you count the usable minutes for any length of run, and how many are needed?
5. If the usable minutes are enough, can the batteries always be arranged? Show `fill-lanes`, then step through it. Ask why battery 2 is never in two computers at once.
6. With that test, what is the simplest way to find the longest run? Show `each-time`, then step through it.
7. The answer can be in the billions. If one time works, what do you know about every shorter one? Show `one-split`.
8. So what does one test in the middle tell you? Show `halve-times`, then step through it.
9. Why is the middle rounded up here?

## Traps

- **Taking the average charge.** Ask: "If one battery is huge and the rest are tiny, how long can two computers run?" Let them run `one-huge`.
- **Forgetting the cap.** Ask: "Can a battery give a run more minutes than the run lasts?" Let them run `one-huge`.
- **Using only the n largest batteries.** Ask: "What can a spare battery do after a first one drains?" Let them run `pool-leftovers`.
- **Rounding the middle down.** When low and high are next to each other, the middle is low again. If it works, nothing moves and the loop never ends. Let them run `example-1`.
- **Overflowing the total.** Ask: "How big can the sum of all the batteries get?" Let them run `sum-past-32-bits` with 32-bit sums.

## Prerequisites

- Summing an array in one pass.
- Binary search on a range of numbers.
- Saying why a rule that holds for one length of run holds for every shorter one.
