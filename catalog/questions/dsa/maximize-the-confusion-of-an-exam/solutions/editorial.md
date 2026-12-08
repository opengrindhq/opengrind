## Check every stretch from every start

A stretch can become one letter with at most `k` changes exactly when the other letter appears at most `k` times in it. So for each start, extend the stretch one answer at a time, keep the counts of `T` and `F`, and stop as soon as both counts are above `k`. Extending a stretch only adds answers, so a stretch that fails never becomes valid again.

Each start can take up to n steps, so the time is O(n²) and the space is O(1). That is fine for a short key, but a key of fifty thousand answers has far too many stretches.

## Slide a window over the answers

Keep one window of answers, with a count of `T` and a count of `F` inside it. For each new answer on the right:

1. Add it to the window.
2. While both counts are above `k`, remove the answer on the left and move the left end forward.
3. Record the window's length if it is the longest so far.

A stretch inside a valid stretch is valid too. So when the right end moves forward, the earliest left end that works can only stay or move forward, never back. Each answer therefore enters the window once and leaves it at most once.

Take the key `T, F, T, F, T` with `k = 1`. Each row is one step: add the answer at the right end, then drop answers from the left while both counts are above 1.

| Right end | Window after the step | T count | F count | Length |
|---|---|---|---|---|
| 0 | T | 1 | 0 | 1 |
| 1 | T F | 1 | 1 | 2 |
| 2 | T F T | 2 | 1 | 3 |
| 3 | F T F (the first T was dropped) | 1 | 2 | 3 |
| 4 | T F T (the first F was dropped) | 2 | 1 | 3 |

The longest valid window has length 3. Changing its one `F` to `T` gives three `T`s in a row, so the answer is 3.

The time is O(n) and the space is O(1).
