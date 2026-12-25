## Try every pick

A run takes some entries and leaves the rest. The hard part is the repeats: with two 2s in the list, taking the first or the second can give the same run.

The simplest plan builds everything and checks it after. Each entry is taken or left, so `n` entries give 2 × 2 × … = 2^n picks. One number can hold a whole pick: its binary digits say which positions to take. Counting from 0 to 2^n - 1 goes through every pick once.

Keep a pick if it has at least two entries and never drops. Put it in a set, which holds equal runs once. The picture below does this on `[1, 2, 2]`. Watch for the crossed-out boxes.

<figure data-figure="every-pick"></figure>

No pick is missed, so no run is. But eight boxes were built to find three runs. On fifteen equal entries it is far worse: 32,768 picks for 14 runs.

Building and checking one pick takes up to `n` steps, so the time is O(n × 2^n). The set can hold about 2^n runs of up to `n` entries, which is O(n × 2^n) space.

## Grow runs and skip repeats at each step

Most of those picks were hopeless early. Once a run drops, nothing added later can mend it. And once a value was tried in some place of a run, trying an equal one there can only repeat work. So grow each run one entry at a time, and cut both cases before they are built.

Each place in the run has its own choices: every later entry in the list. Go through them in order.

- An entry smaller than the last one taken is a drop. Skip it.
- A value already tried in this place is a repeat. Skip it.
- Otherwise take it, record the run if it has two or more entries, and fill the next place the same way. Then take the entry back out and try the next choice.

This is backtracking. To spot repeats, each place keeps its own small set of tried values.

The picture below runs this on `[2, 3, 1, 3]`. The tree has a box for all sixteen picks. Watch how a cut takes everything after it too.

<figure data-figure="skip-repeats"></figure>

### Why nothing is lost

Skipping the second 3 is safe because the first 3 was tried in the same place. Every entry after the second 3 also comes after the first. So any run the second 3 could make there, the first 3 has already made.

No run comes up twice either. Two different branches split at some place, and there they took different values.

You may want to sort first, so that equal values are neighbours. That would change the question, because a run must keep the list's order. On `[9, 1, 9]`, sorting would add `[1, 9, 9]`, which is not a run of the list.

### The set must be new for each place

A tempting slip is one set for the whole search. The picture below runs that on `[1, 2, 2]`. The red boxes are never built, and two of them are real runs.

<figure data-figure="one-set"></figure>

The second 2 is a repeat only when the first 2 was tried in the same place. When the first 2 is already in the run, taking the second one makes something new.

### Cost

If the entries are all different and only rise, almost every pick is a run. That is about 2^n runs, and copying one takes up to `n` steps. So the time is O(n × 2^n), and the answer takes as much space.

Besides the answer, the code keeps the current run, the open calls and one set for each. The open sets cover separate stretches of the list, so together they hold at most `n` values. That is O(n) extra space.
