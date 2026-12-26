## Check each student's start and finish

One student never affects another, so we can judge each of them alone. The care goes into one question: what exactly makes a student count?

The most literal way is to go through every minute of a student's session and look for `query_time`. A session can last 1,000 minutes, so that is up to 1,000 checks for each student. With 100 students, that is 100,000 checks.

We don't need the minutes in between. A session has no breaks, so there are only two ways not to be working at a given minute. The session is already over, or it has not begun.

The picture below shows both, at minute 5. Watch the blue stretch: it is on one side of the stripe, then on the other.

<figure data-figure="outside"></figure>

If neither is true, the student is working. In code, that is two comparisons:

`start <= query_time` and `query_time <= end`

The next picture checks three students at minute 6. Watch the count: it grows only when the orange stripe meets the session.

<figure data-figure="check-each"></figure>

### Why it's correct

The first comparison rules out a student who has not begun. The second rules out one who is already over. Nobody else can be away at that minute, so a student who passes both is working then. Each student is checked exactly once, so nobody is missed or counted twice.

### Ways to get it wrong

**Leaving out the two ends.** The start minute and the finish minute both belong to the session. Writing `<` in place of `<=` drops a student who starts or finishes at exactly `query_time`. The picture below runs that wrong check with `query_time = 3`, where every session starts at minute 3.

<figure data-figure="strict-ends"></figure>

A finish at exactly `query_time` counts too. With sessions 1 to 7 and 10 to 20, one student is working at minute 7.

**Checking only the finish.** A student who has not started has not finished either, so `query_time <= end` alone lets them in. With sessions 15 to 30 and 20 to 40, nobody is working at minute 10. This check returns 2.

### Cost

This is one pass over the students. Each student needs at most two comparisons, however long the session is. For `n` students that is O(n) time. Every student has to be looked at, since any one of them could change the answer, so no method can skip some. We keep one count, so the extra space is O(1).
