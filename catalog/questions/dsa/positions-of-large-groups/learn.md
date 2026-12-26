## Pattern

One pass that remembers where the current run started, and measures the run when it ends. It is a small case of two pointers moving the same way.

## Key insight

A run ends when a different letter comes, or when the string is over. If the loop goes one position past the last letter, one check handles both.

## Questions that lead there

1. Show `question`. Which runs do you see, and which are large?
2. You read the letters one at a time. At which moment do you know that a run is over?
3. What must you remember from earlier in the run to write its pair?
4. The run started at `start`, and the first different letter is at `i`. How long is the run? Where is its last letter?
5. Show `walk`, then step through it until the first run ends. Was it large? Where does the next run start?
6. What happens to a run that is too short? Step on past the letter on its own.
7. Show `last-run-lost`, then step through it. What would have ended the last run?
8. How could the same check end it? Go back to `walk` and look at its last step.
9. How many steps does the loop take for `n` letters?

## Traps

- **Losing the last run.** Stopping at the last letter fails on `large-at-end`. Ask which line writes the run that reaches the end.
- **Asking for more than three.** A run of exactly three is large. Let them run `exact-three-chars`.
- **Ending the pair at i.** When the run ends, i is already on the next letter. Let them run `example-1`, and ask what is at the end position they wrote.
- **Starting the next run one too late.** The letter that ends a run is the first of the next one. Moving start past it fails on `adjacent-large-groups`.
- **Counting a letter over the whole string.** Two runs of the same letter are separate. Let them run `same-letter-twice`.

## Prerequisites

- Reading a string by position.
- Working out a length from two positions.
