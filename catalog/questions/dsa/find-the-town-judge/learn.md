## Pattern

Count two things for each person in one pass over the pairs, then pick out the one whose counts fit.

## Key insight

The judge gives no trust and receives trust from everyone else. Two tallies per resident are enough to test both, so each pair is read once and never compared with another pair.

## Questions that lead there

1. Checking every resident against every pair works. How many checks is that for a thousand residents and ten thousand pairs?
2. What must be true of the judge's trust given? And of trust received?
3. Can you record both numbers for everyone while reading the pairs once?
4. After that one pass, how many residents can meet both conditions?
5. What should happen for a town with one resident?

## Traps

- **Picking the most trusted resident.** Ask: "Can the most trusted resident still trust someone?" Let them run `trap-most-trusted`.
- **Picking the first resident who trusts nobody.** Ask: "Who else has to trust them?" Let them run `trap-first-idle`.
- **A town of one.** Ask what the rules say when nobody else exists. Let them run `lone-resident`.

## Prerequisites

- Arrays indexed by label.
- Counting in a single pass.
