## Scan every starting value

The entries we keep must be different, and they must fit in a run of `n` consecutive whole numbers, where `n` is the length of `nums`. So for any run, the kept entries are the distinct values inside it. Each entry that is not kept is changed, and a changed entry can always be set to the missing number of the run.

Pick each distinct value as the smallest number of the run. Count the distinct values from there up to that value plus `n - 1`, and keep the largest count. The answer is `n` minus that count.

Each start needs a full pass over the array, so with `d` distinct values this is O(n × d), which is O(n²) in the worst case. At 100,000 entries that is far too slow.

## Sort the distinct values and slide a window

Sort the distinct values. The run that keeps the most values always starts at one of them, and it covers a range of values from the first kept value to the last. So slide a window over the sorted values: a window `[left, right)` is valid while its last value minus its first value is at most `n - 1`.

Move `left` one step at a time. `right` only ever moves forward, because a window that starts later can reach at least as far. The largest window seen is the most values that can stay, and the answer is `n` minus that. Sorting costs O(n log n), and the sliding pass is O(n), so the time is O(n log n). The space is O(n) for the sorted values.

Take the first example, `[1, 2, 2, 3]`. The distinct sorted values are 1, 2 and 3, and `n - 1` is 3. Starting at 1, the window reaches 3, since 3 - 1 = 2 is at most 3. That keeps three values, so the answer is 4 - 3 = 1: change one of the 2s to 4.
