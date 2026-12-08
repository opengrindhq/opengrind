## Pattern

Keep partial sums in a structure that is cheap to read and cheap to change, instead of rebuilding them.

## Key insight

A range sum is a difference of two prefix sums. When one value changes, only a few stored partial sums need the change, if each stored sum covers a block whose length is a power of two. Both reading and changing then cost about log n steps.

## Questions that lead there

1. What does one update change in the array, and what does it change in the prefix sums?
2. If the prefix sums are rebuilt after each update, how long does the whole sequence of calls take?
3. Can you store sums over blocks instead of single positions? What block lengths would make the work small?
4. When an update changes one value, how much does the stored sum of a block change?
5. A range sum is the prefix through right minus the prefix before left. What is the prefix before index 0?

## Traps

- **Replacing a value without the change.** Ask what the tree still counts after a value changes twice. Let them run `revert-update`.
- **The left edge.** Ask what the total before index 0 is. Let them run `left-edge`.
- **Rebuilding on every update.** Ask how many updates the large test makes. Let them run `large-update-heavy`.

## Prerequisites

- Prefix sums, and how a range sum follows from two prefix sums.
- Binary numbers, and the lowest set bit of a number.
