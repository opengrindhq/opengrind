## Scan the open runs

Every number has to go somewhere: at the end of a run, or at the front of a new one. The hard part is that some numbers can go to more than one run, and a bad choice only shows up later.

Take the numbers in order and keep a list of the runs so far, each with its last value and its length. A number `x` can join any run that ends at `x - 1`. If none does, `x` opens a new run. At the end, every run must have at least three numbers.

When several runs could take `x`, the shortest one should have it. A long run can stop any time. A short run still needs numbers.

The picture below runs this on `[4, 5, 6, 6, 7, 8, 9]`. Watch the step where 7 arrives and both runs end at 6.

<figure data-figure="shortest-first"></figure>

### Why the choices are safe

**Joining beats opening.** Say a valid split opens a run at `x` while another run stops at `x - 1`. Glue the two together. The result is one longer run, and the split is still valid.

**The shorter run goes first.** Say a valid split gives `x`, and all that follows it, to the longer run. Hand that whole tail to the shorter run instead. The shorter run was long enough with no tail, so the longer one is too. The shorter run only grew.

### The trap: the first run found

It is tempting to give `x` to the first run that fits. The picture below does that on the same list. Run A grows to six numbers while run B stays at one.

<figure data-figure="first-found"></figure>

### Cost

Each number looks at every run. If all `n` numbers are equal, each opens its own run, so the last number looks at `n - 1` of them. For 10,000 numbers that is about 50 million looks. The time is O(n²), and the list of runs takes O(n) space.

## Count the unused numbers

The scan needs lengths only because a run can be too short. So never let a run be short. When a number starts a run, book the next two numbers for it at once. Now every run has three numbers from its first moment.

After that, all runs ending at the same value are equally good. We don't need the runs at all, only two counts for each value:

- how many copies are unused
- how many runs end there.

Walk the list, and ask three questions about each number `x`, in this order:

1. Are all copies of `x` used? Then this one was booked earlier. Skip it.
2. Does a run end at `x - 1`? Then `x` joins it, and that run now ends at `x`.
3. Are `x + 1` and `x + 2` both unused? Then start a run with all three. It ends at `x + 2`.

If all three answers are no, `x` has no place, and the answer is `false`.

The picture below walks the first example. A start fills three squares, a join fills one, and a booked number fills none.

<figure data-figure="two-counts"></figure>

Making the choice that is safe now, and never taking it back, is called a greedy algorithm.

### Why the answer is right

If the walk reaches the end, every number is in a run of at least three. So the split exists.

If it stops at `x`, no split exists. Joining is always safe, for the reason above. When no run can be joined, `x` must start one in any split, and that run needs `x + 1` and `x + 2`. So nothing we did was a mistake that another split could avoid. The picture below shows a list that stops this way.

<figure data-figure="no-place"></figure>

Both numbers must be checked, not only `x + 1`. On `[1, 2, 4, 5, 6]`, code that checks only the next number accepts the run 1, 2 and answers `true`. The answer is `false`.

The order of the questions matters too. On the first example, starting a run at 4 before trying to join uses up the 6. The second 5 then has nowhere to go.

### Cost

One pass counts the copies and one pass places them. Each number needs a few lookups in a hash map, so the time is O(n). The two maps hold at most a few entries for each different value, so the space is O(n).
