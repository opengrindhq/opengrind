## Check every record

One record is easy to judge: count its `A` days and look for `LLL`. The trouble is how many records there are. Each day has three choices, so `n` days make 3^n records.

The simplest way is to judge them all. Fill in every day but the last, then try each of the three letters on the last day. Keep the records that pass both rules.

The picture below does this for the first example, `n = 3`. Each step takes one start of two days. Watch the middle column: it says which letters the last day may be.

<figure data-figure="all-records"></figure>

It is correct, because every record is built and judged once. But 40 days already make over 10^19 records. The time is O(3^n · n), and the space is O(n) for the record being judged.

## Count by absences and trailing late days

Look down the middle column again. `AP` and `PA` are different starts, yet both allow only `P` and `L`. The next day never needs the whole start. It asks two things:

- **How many `A` days are there?** 0 or 1, because a second one breaks the record.
- **How many `L` days in a row are at the end?** 0, 1 or 2, because a third one breaks it.

Two records with the same two answers can grow in exactly the same ways. So we never need the records themselves. Two choices times three gives six groups, and one count for each is enough.

Every record in a group can take these letters:

- **`P`** ends the run of `L` days. The `A` count stays the same.
- **`A`** ends the run too, and is allowed only when there is no `A` yet.
- **`L`** makes the run one longer, and is allowed only when the run is shorter than two.

The picture below carries the six counts through three days. The left grid is before today, and the right one is filled from it. On day 3, watch the count for two `L` days: it feeds the blue and orange boxes, but no green one.

<figure data-figure="six-counts"></figure>

The six counts end at 4, 2, 1, 8, 3 and 1. They add up to 19, the same as checking all 27 records.

This is dynamic programming: each day's counts are worked out only from the day before. The six groups are often called states.

### Why it is correct

Take the last letter off a good record, and what is left is a good record one day shorter. That shorter record was counted once, in one group. So each longer record is counted exactly once, and the six groups never overlap.

The counts get huge, so take each sum modulo 10^9 + 7. The rules look only at the group, never at the size of a count, so the final remainder is right.

Three slips break it:

- **Letting `A` keep the run of `L` days going.** Then `LLAL` looks like three in a row and is lost. Three days still give 19, but four days give the wrong answer.
- **Writing over counts still being read.** Fill a new grid each day. Otherwise a letter added today is counted as part of yesterday.
- **Leaving out the modulo.** Short records still pass. The exact count first passes 10^9 + 7 at 29 days.

### Cost

Each day deals out six counts, to at most three boxes each. That is the same work every day, so the time is O(n). Only two grids of six counts are kept, so the space is O(1).
