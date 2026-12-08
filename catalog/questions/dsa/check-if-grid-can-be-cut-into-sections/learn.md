## Pattern

Sort intervals by their start, and track how far the earlier ones reach.

## Key insight

A line can sit in front of a block only if no earlier block reaches past it. One running maximum of the furthest edge tells you that for every block in one pass, so two such places in one direction are enough.

## Questions that lead there

1. If you sort the blocks by where they start, what does the list look like when a line fits?
2. How many lines make three strips?
3. Does one block that reaches far ahead block a line for every block after it?
4. What single number summarises how far the earlier blocks reach?
5. Why do both directions need the same check?

## Traps

- **One place is not two.** Ask: "How many strips does one line make?" Let them run `trap-one-gap`.
- **Neighbours only.** Ask: "Can a long block earlier in the order still reach past the gap?" Let them run `trap-consecutive`.
- **One direction only.** Ask: "What if the two lines are vertical?" Let them run `trap-vertical-only`.

## Prerequisites

- Sorting records by one field.
- Tracking a running maximum in a single pass.
