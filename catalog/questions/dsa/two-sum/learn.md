## Pattern

One pass over the list, looking up each number's partner among the numbers already seen.

## Key insight

Every number has exactly one partner that would finish the pair: the target minus that number. If you can ask "have I seen that value?" in constant time, one pass is enough.

## Questions that lead there

1. Show `question`. How would you find the two numbers with no cleverness at all?
2. Show `every-pair`, then step through it. How many pairs does one sum settle?
3. How many pairs is that for 10,000 numbers?
4. Take one number, the 8. With target 9, which values could finish its pair?
5. How could you tell whether that value came up earlier, without scanning back?
6. Show `lookup`, then step through it. When a lookup finds nothing, which pairs does it rule out?
7. The 8 needs a 1, and the 1 comes later. Why is that pair not missed?
8. Should you add the current number before or after looking for its partner? What happens if the target is double the number?
9. Once you find the partner, which two positions do you return?

## Traps

- **Sorting first.** Ask: "Once you sort the list, do the positions still mean what they did?" Let them run `unsorted-trap`.
- **Only neighbours.** Ask: "Do the two numbers have to sit next to each other?" Let them run `ends-pair`.
- **Using one number twice.** Ask: "If the target is double a value that appears once, can that value be half of the answer?" Let them run `half-target`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
