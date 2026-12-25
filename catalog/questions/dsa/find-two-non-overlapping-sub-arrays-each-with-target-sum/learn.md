## Pattern

A sliding window that finds each matching run, plus a record of the shortest one finished so far.

## Key insight

Fix the later run of the pair. Its best partner is the shortest matching run that finishes before it starts, so one number per position is all we need from the past.

## Questions that lead there

1. Show `question`. Which runs add up to the target? Which two of them can't be used together, and why?
2. How would you find every matching run with no cleverness? Show `every-run`, then step through it.
3. When a walk reaches or passes the target, why can it stop?
4. Now you have the matching runs. How do you find the best two? Show `every-pair`, then step through it.
5. How many pairs is that if 100,000 numbers each match by themselves?
6. Fix the later run. Which earlier runs could go with it, and which one is best? Show `one-partner` one stage at a time.
7. So what is the one thing to write down at each position?
8. The walks add the same numbers again and again. When the sum passes the target, what can we drop for good? Show `record`, then step through it.
9. Can two matching runs end at the same position?
10. A run starts at `left`. Which box of the record do we read? Show `pair-up`, then step through it.
11. Both passes move the same window. Could one pass do both jobs?

## Traps

- **Taking the first run that finishes.** It can be long. Ask: "Must the best pair use that run?" Let them run `greedy-trap`.
- **Pairing a run with itself.** Ask: "Where did the shortest run so far end?" Let them run `overlap-trap`, then step through the own-partner picture.
- **Wanting the partner to end right before the run starts.** There may be a gap between the two. Let them run `ends`.
- **Dropping from the left when the sum equals the target.** The match is gone before it is seen. Let them run `two-threes`.

## Prerequisites

- Arrays, and keeping a running sum.
- A window with two ends that only move forward.
