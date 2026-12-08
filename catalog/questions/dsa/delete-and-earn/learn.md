## Pattern

Count by value, then walk the values in order and make a skip-or-take choice where a value blocks the one beside it.

## Key insight

Every copy of a value is taken or lost together, so the points for a value are its value times its count. After that, the values form a line in which a value and the one right beside it cannot both be taken.

## Questions that lead there

1. When you pick one copy of a value, what happens to the other copies of that same value?
2. Which numbers does picking a value remove?
3. If you group the copies by value, what is each group worth?
4. Put the values in order on a line. Which pairs of values conflict?
5. Walking along that line, what is the choice at each value, and what does it depend on?
6. What do you need to remember as you walk?

## Traps

- **Taking the biggest value first.** Ask what a 2 deletes that five 1s would have earned. Let them run `trap-biggest-first`.
- **Sorting the list by position.** Ask whether two copies of the same number block each other. Let them run `trap-positions`.
- **Stopping one short of the top value.** Ask what the walk does with the largest value. Let them run `lone-top`.

## Prerequisites

- Counting with a map or an array indexed by value.
- Comparing a choice with the best answer so far, a step back.
