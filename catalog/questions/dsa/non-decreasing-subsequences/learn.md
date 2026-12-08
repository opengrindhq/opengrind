## Pattern

Grow a list one entry at a time, trying each possible next entry, and remove the copies that different positions make.

## Key insight

A run only ever grows, so a drop is never built. And two equal values at the same step lead to the same runs, so only the first one at each step needs trying.

## Questions that lead there

1. Pick the first entry of a run. Which later entries can follow it?
2. If you list the runs that start at the first entry, what does the next step look like?
3. Two equal values in the same spot can start the same run. How many times would you list it?
4. Where could you keep track of the values you have already tried, so that you only try each once per step?
5. Does that memory need to survive when you go back up a step?

## Traps

- **Listing repeats.** Ask how many runs `repeat-trap` has. Let them run it and count.
- **Strictly increasing.** Ask whether a run may hold the same value twice. Let them run `strict-trap`.
- **One set for everything.** Ask what a value that was tried in one branch does to the others. Let them run `rising-four` and count the runs that start with 2.

## Prerequisites

- Lists and building a value one step at a time.
- Sets for "seen before" checks.
- Thinking about the same answer reached from different positions.
