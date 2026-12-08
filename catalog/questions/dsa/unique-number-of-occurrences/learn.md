## Pattern

Tally each value once, then compare the tallies with one another.

## Key insight

Two values fail only when their counts match, so the check is on the counts, not on the values. Count each value once, then ask whether any two counts are equal. Collecting the counts in a set answers that without comparing pairs.

## Questions that lead there

1. What is the count of each value in `[4, 4, 4, 7]`?
2. What exactly makes the answer `false`?
3. How could you find two equal counts without comparing every pair?
4. If you read the list only once, what would you store as you go?
5. Does a negative value need any special handling?

## Traps

- **Checking for repeated values.** A value that repeats is fine. Only equal counts matter. Ask what the statement compares. Let them run `repeats-distinct-counts-trap`.
- **Using the value as a position.** A negative value is not a position in a list. Ask what a list index does with a negative number. Let them run `negative-wrap-trap`.

## Prerequisites

- Counting items with a map from key to count.
- Lists, and comparing values or counts with a set.
