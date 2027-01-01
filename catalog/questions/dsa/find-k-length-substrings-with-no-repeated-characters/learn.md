## Pattern

A sliding window of fixed size. Update what you know about the window from the letter that enters and the letter that leaves, and never read the whole window again.

## Key insight

Moving the window changes only two letters, so at most two counts change. The window has no repeats exactly when its counts have k entries.

## Questions that lead there

1. Show `question`. Does the run under the brace count? Why not?
2. How would you find the answer with no cleverness at all? Show `every-window`, then step through it.
3. If you keep one copy of each letter in a window, how many must be left for the window to count?
4. What do the orange cells say about the work? How much is that for 100,000 letters and a k of 5,000?
5. Go from one window to the next. Which letters change?
6. How could you know how many different letters are inside without reading the window again?
7. One e leaves, but another e is still inside. What should your record of e say? Show `slide`, then step through it.
8. When a count reaches 0, what should happen to its entry, and what goes wrong if it stays?
9. What goes wrong if letters never leave the counts? Show `stale`, then step through it.
10. What is the answer when k is 27, and why?

## Traps

- **Remembering letters that have left.** A letter outside the window must stop blocking windows. Show the picture where nothing leaves the counts, then let them run `stale-count-trap`.
- **Leaving an entry at 0.** The number of entries is then too high. Ask what the entries say once the last z has left. Let them run `stale-count-trap`.
- **Forgetting that a copy is still inside.** With a set, one copy leaving wipes out the record of the other. Ask what the record says after one e leaves "treetop". Let them run `example-2`.
- **Removing a letter one step early.** The window then holds only k − 1 letters and never counts. Ask how many letters are inside when the first one should leave. Let them run `whole-distinct`.

## Prerequisites

- Strings, and reading one by position in a single pass.
- Counting with a hash map, and removing an entry when its count reaches 0.
