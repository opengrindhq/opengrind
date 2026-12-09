## Pattern

A small design question over fixed-format strings: store records, then filter them by a range whose bounds are rounded to a unit.

## Key insight

Every field has a fixed width and leading zeros, so comparing two timestamps as text gives the same order as comparing them as times. Each unit ends at a fixed character: 4 for Year, then 7, 10, 13, 16 and 19. Keep only that many characters of start, end and every stored timestamp, and the range check is two string comparisons. Sort the matching ids before returning them.

## Questions that lead there

1. In the first example, at Day granularity, why does log 1 match when it is at 08:30 and start says 12:00?
2. So what happens to the fields finer than the granularity, in the bounds and in each log?
3. If you compare `"2009:03:14"` and `"2009:03:15"` as plain text, do you get the same answer as comparing the dates? Would that still hold if months were written without a leading zero?
4. Where in the string does each unit end? Count the colons too.
5. Once each string is shortened to that length, what exactly decides whether a log is in the range?
6. What order do the ids come out in, and what order does the answer need?

## Traps

- **Rounding only one bound.** The candidate shortens end and each log but compares start in full, so a log earlier in start's year drops out. Ask: at Year granularity, does the month written in start change anything? Let them run `year-spans-months`.
- **Ignoring the granularity.** The candidate compares full timestamps because text order is already time order. Ask what a log late in end's month should do. Let them run `month-across-new-year`.
- **Strict end.** The candidate writes less than for the end bound and loses logs inside the end's unit. Ask whether the range includes its end. Let them run `hour-end-inclusive`.
- **Ids in arrival order.** The candidate returns matches in the order they were put. Ask what order the answer needs. Let them run `ids-out-of-order`.

## Prerequisites

- How strings compare character by character.
- Taking the first few characters of a string in your language.
- Sorting a list of integers.
