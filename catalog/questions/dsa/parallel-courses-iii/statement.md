A school runs `n` courses, numbered from 1 to `n`. Some courses have prerequisites. A pair `[a, b]` in `relations` means course `a` must be finished before course `b` can start.

Course `i` takes `time[i - 1]` months. The first courses start at month 0. Any number of courses can run at the same time, and a course can start as soon as all its prerequisites are finished.

Return the fewest months needed to finish every course.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`
- `0 <= relations.length <= 5 * 10^4`
- `relations[j].length == 2`
- `1 <= relations[j][0], relations[j][1] <= n`
- `relations[j][0] != relations[j][1]`
- Every pair in `relations` is different.
- `time.length == n`
- `1 <= time[i] <= 10^4`
- The prerequisites contain no cycle, so every course can be finished.
