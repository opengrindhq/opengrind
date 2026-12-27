## Pattern

A sweep line: turn each interval into two changes, sort the changes by time, and keep a running total.

## Key insight

The total in use changes only when an interval starts or stops. So one walk over those moments, in time order, meets every total there is.

## Questions that lead there

1. Show `question`. Pick any moment. Which intervals are running then, and what do they use together?
2. There may be a billion moments. At which ones can the total go up?
3. So which moments are enough to check? Show `each-start`, then step through it.
4. At time 4, one interval ends and another starts. Do both count?
5. How many checks is that for 100,000 intervals? What is worked out again and again?
6. Take one interval alone. How many times does it change the total, and by how much? Show `two-changes`, then step through it.
7. In what order should we add these changes? Show `walk`, then step through it.
8. When a stop and a start fall at the same time, which must be added first? Ask for a guess, then show `tie`.
9. Where does the time go now, in the sorting or in the walk?

## Traps

- **Adding a start before a stop at the same time.** Ask: "At time 5, is the first interval still using anything?" Let them run `touching-trap`.
- **Never taking the counts away.** The total then only grows. Ask what is in use after the first interval stops. Let them run `separate-groups`.
- **Looking for the moment with the most intervals.** One interval can use more than several others together. Let them run `early-spike`.
- **Walking the intervals in the order given.** The changes must be in time order. Let them run `shuffled`.

## Prerequisites

- Sorting a list by one value, then by a second when the first is equal.
- Keeping a running total and the largest value seen so far.
