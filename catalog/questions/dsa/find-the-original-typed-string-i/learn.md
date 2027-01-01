## Pattern

One pass over a string, comparing each letter with the one before it.

## Key insight

A run of `L` equal letters can be made shorter in `L - 1` ways. It also has `L - 1` letters that match the letter before them. So counting the matches counts the shorter texts, and the screen text adds one more.

## Questions that lead there

1. Show `question`. Why could the middle row be what Dana meant, and why not the bottom row?
2. If Dana made no mistake, what is the text?
3. Take the run of three e's. How many e's could Dana have meant? Which of those choices give a shorter text?
4. How would you write out every possible text? Show `write-out`, then step through it.
5. How many shorter texts does a run of two give? A run of three? A run of one?
6. Could two different runs ever give the same text?
7. We only need how many there are. Which letters of a run stand for a shorter text, and how can you spot one without measuring the run?
8. Show `count-matches`, then step through it. Why does a letter that differs from the one before it add nothing?
9. Why do we add the runs' counts and not multiply them?

## Traps

- **Counting a letter that comes back later.** Ask: "Could one held key have put both of these x's here?" Let them run `repeats-apart`.
- **Counting one text for each long run.** Ask how many lengths a run of four can be cut to. Let them run `three-runs-of-four`.
- **Multiplying the choices of the runs.** Ask how many mistakes it takes to shorten both runs. Let them run `double-pairs`.
- **Starting the count at 0.** Ask what Dana meant if there was no mistake. Let them run `single-letter`.

## Prerequisites

- Looping over a string with an index.
- Comparing a letter with the one before it without reading outside the string.
