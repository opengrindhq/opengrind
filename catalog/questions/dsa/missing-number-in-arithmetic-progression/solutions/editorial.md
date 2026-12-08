## Find the step first

The full progression has N + 1 values: the N we see plus the missing one. Its first value is the first value we see, and its last value is the last value we see. So its step is the span between them divided by N. The division is exact, because every value is a whole number. Reading the step from the first two values is wrong: if the gap sits there, that step is double the real one.

## Compare each spot with its expected value

The value at index i is `first + i * step` if it sits before the gap, and `first + (i + 1) * step` after it. So the check "value equals expected" is true up to the gap and false after it. The first index where it is false is the gap, and the missing value is `first + i * step` there.

## Halve the range

Start with the whole index range. Check the middle index. If the value matches, the gap lies to the right; otherwise the gap is at this index or to its left. Keep halving until one index is left. Each check is constant work, so the time is O(log N) and the space is O(1).

## Walkthrough

Take `arr = [1, 3, 5, 9, 11]`. The step is (11 - 1) / 5 = 2. The range starts at 0 to 4. The middle index 2 holds 5, and its expected value is 1 + 2 * 2 = 5, so it matches and the range becomes 3 to 4. The middle index 3 holds 9, and its expected value is 7, so it is a mismatch and the range becomes 3 to 3. The missing value is 1 + 3 * 2 = 7.

A linear scan with the same check also gives the right answer, but it reads every value, so it misses the O(log N) requirement.
