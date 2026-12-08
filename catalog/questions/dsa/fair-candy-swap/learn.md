## Pattern

Turn a condition on a pair into a condition on one element, then look that element up in a set.

## Key insight

A swap changes the two totals by equal amounts in opposite directions. So the two boxes must differ by exactly half the gap between the totals. Once one box is fixed, the other is known, and checking whether it exists is one lookup.

## Questions that lead there

1. If you swap a box from each side, what happens to Alice's total? What happens to Bob's?
2. For the totals to match after the swap, what must the difference between the two boxes be?
3. Suppose you know Alice's box. What size must Bob's box be?
4. How do you check quickly whether a size is in Bob's list?
5. Does the answer need the pair checked in any particular order?

## Traps

- **Using the wrong sign.** Ask which total goes up when Alice gives a box away. Let them check the sign with `single-bob-box`.
- **Walking two sorted lists the wrong way.** Ask which pointer should move when the gap is too small. Let them run `single-bob-box`.
- **Using the whole gap instead of half.** Ask what a swap changes each total by. Let them run `many-answers-pair`.

## Prerequisites

- Sets and fast membership checks.
- Writing a condition about two unknowns and solving for one.
