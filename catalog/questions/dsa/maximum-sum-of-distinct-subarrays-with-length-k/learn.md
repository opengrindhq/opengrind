## Pattern

A sliding window of fixed size. Update what you know about the window from the value that enters and the value that leaves, and never read the whole window again.

## Key insight

Moving the window changes only two values. So the sum changes by two numbers, and a count of each value in the window changes in two places. The window has no repeats exactly when the counts have k entries.

## Questions that lead there

1. Show `question`. What two things must be true of a run before its sum can be the answer?
2. How would you find the best run with no cleverness at all? Show `every-run`, then step through it.
3. The largest sum in that picture is crossed out. Why?
4. What do the orange cells say about the work? How much is that for 100,000 values and a k of 50,000?
5. Go from one run to the next. Which values change, and how do you update the sum?
6. How could you know that the window has no repeats without reading all of it again?
7. One 4 leaves, but another 4 is still inside. What should your record of 4 say? Show `slide`, then step through it.
8. When a count reaches 0, what should happen to its entry, and what goes wrong if it stays?
9. What is the answer when no run counts, and what does that say about where the best should start?
10. What goes wrong if values never leave the counts? Show `stale`, then step through it.

## Traps

- **Ignoring repeats.** The largest sum can come from a run that repeats a value. Let them run `duplicate-biggest`.
- **Remembering values that have left.** A value outside the window must stop blocking runs. Show the picture where nothing leaves the counts, then let them run `never-forget`.
- **Forgetting that a copy is still inside.** With a set, one copy leaving wipes out the record of the other. Ask what the record says after the first 1 leaves. Let them run `copy-stays`.
- **Allowing shorter runs.** Only runs of exactly k values count, even when a shorter one has no repeats. Let them run `no-valid-window`.
- **A sum in 32 bits.** Ask how large the sum of 100,000 different values can get. In C++ or Java, let them run `permutation-full`.

## Prerequisites

- Arrays and a total kept up to date in one pass.
- Counting with a hash map, and removing an entry when its count reaches 0.
