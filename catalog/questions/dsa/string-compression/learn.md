## Pattern

Scan the list run by run, and write one group of output for each run.

## Key insight

A run of equal characters is fully described by its character and its length. One pass that measures each run is enough. The detail that needs care is that a length takes as many output characters as it has digits.

## Questions that lead there

1. Where does the first run end?
2. Once you know a run's length, what must you write for it?
3. What do you write for a run of one?
4. What does a count of ten need that a count of nine does not?
5. After one run is written, where does the next one start?

## Traps

- **Counting singles.** Ask: "What should a lone character look like in the output?" Let them run `lone-then-run`.
- **Counts of ten and up.** Ask: "How many output characters does the count ten take?" Let them run `ten-equal`.

## Prerequisites

- Reading a list from left to right with an index.
- Writing a whole number as its decimal digits.
