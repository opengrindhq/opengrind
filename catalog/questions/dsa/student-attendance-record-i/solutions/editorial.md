## Rescan at every day

The two rules count in different ways. Absences add up over the whole record. Late days only matter when they touch.

The simplest check judges the record day by day. On each day, count the absences from the start up to today. Then look at the last three days. Two absences, or three late days, means no. If no day fails, the answer is yes.

The picture below does this on `LLALPLL`. The grid has a row for each day and a column for each letter. Watch each row read everything the row above it read, plus one more letter.

<figure data-figure="recount"></figure>

It is correct, because any broken rule shows up on the day it breaks. But the count starts again every day. A record of 1000 days with no broken rule takes about half a million reads. That is O(n²) time and O(1) space.

## One pass with two counters

Yesterday's check already knew the answer up to yesterday. Today adds one letter, so today's numbers follow from yesterday's.

We carry two of them:

- `absences` is the number of absences so far. An `A` adds one.
- `late_run` is the number of late days in a row, ending today. An `L` adds one. Any other letter sets it back to 0.

The picture below reads the same record. Watch `late_run` fall to 0 at the absence, and again at the present day. In the grid, each day now reads one letter, and the reads we skip are crossed out.

<figure data-figure="carry"></figure>

When `late_run` reaches 3, the answer is no. The next picture shows that on `LLLPA`: the last two days are never read.

<figure data-figure="third-late"></figure>

`absences` works the other way: nothing resets it. The picture below shows `PAPAP`, where the present day between two absences changes nothing. After the loop, the answer is yes only if `absences` is less than 2.

<figure data-figure="second-absence"></figure>

### Why nothing is missed

Any three late days in a row have a third day. When we read it, `late_run` is at least 3, and we check it right then. Every absence adds one and none is taken away, so the final total is exact.

### The traps

**Counting every late day.** `LLPLLPLLP` has six late days, but never three in a row. The answer is true.

**Resetting only on a `P`.** An absence ends a late run too. In `LLALPLL`, a run carried across the `A` would reach 3 and wrongly return false.

**Checking `late_run` only after the loop.** By then a later day may have reset it. In `LLLPA` it ends at 0.

**Allowing two absences.** The rule says fewer than two, so exactly two is a no.

### Cost

Each letter is read at most once, with constant work, so the time is O(n). Only two numbers are kept, so the space is O(1).
