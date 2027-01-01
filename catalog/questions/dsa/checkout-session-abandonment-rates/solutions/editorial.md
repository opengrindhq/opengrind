## Look back for a repeat

One event can't tell you if it matters. Session 41 logs step 0, and that may be its first time there. Or it may be a repeat of an event far back in the log.

The simplest way to find out is to look back. For each event, read the earlier ones. If one of them has the same session and the same step, skip this event. If none does, add 1 to the count for that step.

The picture below runs this on the fourth example. Watch session 41, which logs step 0 twice and step 1 once.

<figure data-figure="check-earlier"></figure>

With the counts ready, each rate is one division. We look at those below, because both approaches finish the same way.

The counts are correct, since each session is counted only at its first event for a step. The slow part is the looking back. If 100,000 events hold no repeats, the last one is compared with 99,999 others. In all that is about 5 billion comparisons.

With `n` events and `k` steps, this takes O(n² + k) time. It keeps one count for each step, so the space is O(k).

## Set of sessions per step

Looking back answers the same question every time: has this session been at this step before? We can keep the answer ready instead of reading the log again.

Give each step its own hash set, a collection that holds each value once and finds a value in about one step. When an event arrives, add its session to the set for its step. If the session is there already, nothing changes.

Step through the picture below on the same example. When session 41 repeats step 0, its row doesn't grow.

<figure data-figure="gather"></figure>

Now the size of each set is the number of different sessions at that step. Go through the neighbouring steps and divide. Multiply by 1000 first, then divide and round down. Dividing first and rounding would turn 2 ÷ 3 into 0.

<figure data-figure="compare"></figure>

The last pair shows why the code checks for zero. Nobody reached step 2, so there is nothing to divide by, and the rate is 0.

### Why it's correct

Every event puts its session in the set for its own step, so no session is missed. A set keeps one copy, so none is counted twice. The order of the events doesn't matter, because a set ends up the same either way.

The usual mistake is to count events instead of sessions. In `repeat-events-trap`, session 8 logs step 0 three times. The picture below shows the count reach 4 when only two sessions were there.

<figure data-figure="every-event"></figure>

Another mistake is to keep one set for the whole flow. A session then counts only at the first step it logs. In `full-funnel`, three sessions reach all three steps, and that version returns 0 for both rates.

A rate above 1000 is not a mistake. In `unsorted-steps`, one session reaches step 0 and two reach step 1, so the first rate is 2000.

### Cost

Each event takes about one step, and each of the `k` steps is visited once at the end. That is O(n + k) time. The sets hold at most one entry for each event, so the space is O(n + k).
