## Pattern

One pass over the list, looking up each number's partner among the numbers already seen.

## Key insight

Every number has exactly one partner that would finish the pair: the target minus that number. If you can ask "have I seen that value?" in constant time, one pass is enough.

## Questions that lead there

1. Write the brute force out loud. How many pairs does it check for 10,000 numbers?
2. For one number, what value would finish the pair?
3. How could you tell whether that value came up earlier, without scanning back?
4. Should you store the current number before or after looking for its partner? What happens if the target is double the number?
5. Once you find the partner, which two positions do you return?

## Traps

- **Sorting first.** Ask: "Once you sort the list, do the positions still mean what they did?" Let them run `unsorted-trap`.
- **Only neighbours.** Ask: "Do the two numbers have to sit next to each other?" Let them run `ends-pair`.
- **Using one number twice.** Ask: "If the target is double a value that appears once, can that value be half of the answer?" Let them run `half-target`.

## Prerequisites

- Lists and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
