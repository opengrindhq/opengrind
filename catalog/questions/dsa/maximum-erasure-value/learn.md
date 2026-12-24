## Pattern

A sliding window. It grows on the right, and drops values on the left only when a repeat forces it. Its sum is kept up to date, one addition or subtraction at a time.

## Key insight

When a value repeats, only its old copy and the values before it must go. The rest is still free of repeats and already added up. Because all values are positive, the longest window for each end is also the heaviest for that end.

## Questions that lead there

1. Show `question`. Which runs may be erased, and what is the score of one?
2. How would you find the best run with no cleverness at all? Show `every-start`, then step through it. Why can the rest of a row be crossed out once a value repeats?
3. Look at the last three walks. Which values had already been added up? How much work is that when runs are 10,000 values long?
4. A second copy of a value arrives. Which values in the run must go, and which can stay?
5. Show `make-room`, then step through it. Why must the 3 go, when it isn't the value that repeats? What happens to the sum?
6. Show `window`, then step through it. Why is every run in a column settled by one step? Why is a grey run always lighter than the window above it?
7. Does the longest run always score the most? Show `heaviest` and step to the end.
8. How often can one value join the window, and how often can it leave? What does that say about the total work?

## Traps

- **Moving the left end back.** With last positions in place of a set, ask: "Is the old copy still in the window?" Let them run `old-gap`.
- **Picking the longest run.** Ask whether length and sum always agree. Let them run `longest-beats-heaviest`.
- **Starting afresh at the repeat.** Ask: "Which values before the repeat are still fine?" Let them run `example-1`.
- **Taking out only the old copy.** Ask: "Are the values you kept still neighbours?" Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Sets, and checking whether a value is in one in constant time.
