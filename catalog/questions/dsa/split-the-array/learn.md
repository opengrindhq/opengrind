## Pattern

Counting. Count how often each value appears, then decide from the counts.

## Key insight

A half can take at most one copy of each value. So a value with three copies can never fit. A value with at most two copies always fits, one copy in each half. When every value passes that test, the single values can be shared out to make both halves the same size.

## Questions that lead there

1. In one half, how many copies of a single value can you put?
2. If a value has three copies, where can they go?
3. If a value has two copies, what can you do with them?
4. Once every value has at most two copies, how do you make both halves the same size?

## Traps

- **Counting distinct values.** Ask: "Does having many different values guarantee a split?" Let them run `triple-of-one`.
- **Refusing any repeat.** Ask: "Could a value that appears twice go one copy into each half?" Let them run `one-pair`.

## Prerequisites

- Counting occurrences with a map or a set.
- Reasoning about what fits in a container.
