## Pattern

Remember what you have already passed in a hash set, and stop at the first repeat.

## Key insight

Every value but one appears once. So the first value you meet a second time is the answer, and you never need its full count.

## Questions that lead there

1. Show `question`. How would you find the value with no cleverness at all?
2. Show `count-each`, then step through it. What does it cost to learn that 5 appears once?
3. How many reads could that be for 10,000 positions?
4. If you know a value appears at least twice, do you need to know how many times?
5. So what can you say about the first value you meet a second time?
6. How could you tell that a value came up earlier, without reading back?
7. Show `first-repeat`, then step through it. When a lookup finds nothing, which pairs does it rule out?
8. Why can the walk stop at the second 8, with a position still unread?
9. Should you add the current value before or after looking it up?

## Traps

- **Looking only for neighbours.** Ask whether two copies have to sit side by side. Let them run `adjacent-only-trap`.
- **Looking only two places ahead.** Ask how far apart the two copies can be in an array of four. Let them run `close-only-trap`.
- **Adding before looking.** Ask what the very first value finds in the set. Let them run `example-4`.

## Prerequisites

- Reading an array once from left to right.
- Sets, and what it costs to check whether a value is in one.
