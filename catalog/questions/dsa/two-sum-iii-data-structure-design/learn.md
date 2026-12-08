## Pattern

A table of what has been seen, so that each question is one lookup instead of a search.

## Key insight

A find only needs to know whether some stored number has a partner. Keep a count of each number. For each stored number x, check whether value minus x is stored. When the partner is x itself, it needs a count of at least two.

## Questions that lead there

1. In plain words, what does one find have to decide?
2. If you know one number, which other number would complete a pair with it?
3. How could you tell whether that other number was added, without looking at every stored number?
4. What happens when a number would be its own partner?
5. What must you remember about each number, and what changes when the same number is added again?

## Traps

- Pairing a number with itself. Ask: "Can one copy of 5 make 10?" Let them run `edge-self-not-pair`.
- Dropping repeats. Ask: "If 0 is added twice, how many entries are there?" Let them run `edge-zero-pair`.
- Keeping an old answer. Ask: "What changes after a new number arrives?" Let them run `edge-find-then-add`.

## Prerequisites

- Hash tables and their constant-time lookup.
- Thinking about what a class must remember between calls.
