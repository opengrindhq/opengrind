## Collect all durations and sort

Each keypress duration can be paired with its character. The first key at index 0 has duration `release_times[0]`. For each subsequent index `i >= 1`, the duration is `release_times[i] - release_times[i - 1]`.

Storing each pair `(duration, character)` and sorting descending produces the longest duration at the first position. Since tuple comparisons check the second element when the first matches, sorting in reverse naturally picks the lexicographically larger character on ties.

Collecting and sorting `n` pairs takes O(n log n) time and O(n) space.

## Single pass tracking running maximum

We do not need to store or sort the pairs. Instead, maintain two variables: `max_duration` and `best_key`.

1. Initialize `max_duration = release_times[0]` and `best_key = keys_pressed[0]`.
2. Iterate `i` from `1` to `n - 1`:
   - Calculate duration `dur = release_times[i] - release_times[i - 1]`.
   - Let `ch = keys_pressed[i]`.
   - If `dur > max_duration`, update `max_duration = dur` and `best_key = ch`.
   - Else if `dur == max_duration` and `ch > best_key`, update `best_key = ch`.
3. Return `best_key`.

Walkthrough on `release_times = [10, 25, 45, 55]` and `keys_pressed = "abac"`:

- Index 0: key `'a'`, duration `10`. Best is `('a', 10)`.
- Index 1: key `'b'`, duration `25 - 10 = 15`. Since `15 > 10`, best becomes `('b', 15)`.
- Index 2: key `'a'`, duration `45 - 25 = 20`. Since `20 > 15`, best becomes `('a', 20)`.
- Index 3: key `'c'`, duration `55 - 45 = 10`. Since `10 < 20`, best remains `('a', 20)`.

Return `'a'`.

This processes each keypress exactly once in O(n) time with O(1) auxiliary space.
