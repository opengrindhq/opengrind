## Pattern

Interval lookup: turn keys into numbers that order correctly, then find the one interval that can hold a point.

## Key insight

An address is a base-256 number with four digits, so it fits in one integer that keeps the order. Since ranges never overlap, after sorting by start only the last range starting at or before the query can hold it, and you still have to check that range's end.

## Questions that lead there

1. How would you check one range by hand? What two comparisons decide it?
2. Is `9.5.0.0` before or after `10.0.0.0`? What does a plain text comparison say?
3. How could the four parts become one number that orders the same way? How big can it get?
4. If the table answered a million queries, what would scanning every row cost?
5. With the rows sorted by start, which ranges could still hold the query, and why can the earlier ones not?
6. You found the right candidate range. What must still be true for it to be the answer?

## Traps

- **Comparing as text.** They compare the dotted strings directly. Ask: "As text, which is smaller, 9.5.0.0 or 9.255.255.255?" Run `text-order-trap`.
- **No end check.** They return the city of the last range starting at or before the query. Ask: "Does that range still reach the query?" Run `gap-between-ranges`.
- **End left out.** They write start at most query and query strictly below end. Ask: "Is the last address of a range inside it?" Run `query-equals-end`.
- **32-bit overflow.** They build the number in a signed 32-bit int, so high addresses turn negative. Ask: "What number does 128.0.0.1 become?" Run `whole-space`.

## Prerequisites

- Splitting a string and parsing whole numbers.
- Sorting rows by one field.
- Binary search for the last element not above a target.
