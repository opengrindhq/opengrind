## Pattern

Sort the list, fix two values, then close two pointers in on the values after them.

## Key insight

Fix two values and only a pair is missing. In sorted order, a sum that misses says which end to drop. Too small means left already has its largest partner, so left is finished. Too large means right already has its smallest partner, so right is finished.

## Questions that lead there

1. Show `question`. Can you find four values here that make 7?
2. How would you find every group with no cleverness at all? Show `every-group`, then step through it.
3. How many groups is that for 200 values? How many does one sum settle?
4. If you fix two of the four values, what must the other two add up to?
5. Now sort the list. Show `sweep` up to its first sum. It is too small, with the largest value as a partner. Can any other partner help the left value?
6. So which groups can you cross out without adding them? What does a sum that is too large rule out?
7. Step through the rest of `sweep`. How many groups were really added?
8. Now six 1s, with target 4. How many positions could make the group, and how many groups should come back?
9. Show `repeats`, then step through it. The second value may equal the first. When must it be skipped?
10. How many fixed pairs are there for `n` values, and what does each one cost?

## Traps

- **Repeated values.** Ask how many groups a list of six 1s holds. Let them run `all-ones-trap`.
- **Stopping at the target.** Ask whether a later negative value can bring a sum back down. Let them run `negative-target-trap`.
- **Skipping the second value too early.** A group may use two equal values, as -1 and -1 do in `example-2`. Skip the second value only when it isn't the first one tried after the fixed first value.
- **Overflow.** Ask what the four values in `value-limits-target` add up to, and whether 32 bits hold it. No test fails without the wider type, so talk it through.

## Prerequisites

- Sorting a list, and what it costs.
- Two pointers moving inward from opposite ends.
- Nested loops, and counting how often the inner one runs.
