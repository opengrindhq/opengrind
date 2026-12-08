## Pattern

Filtering rows by a flag and a date range, then listing each title once.

## Key insight

A showing belongs to a month when its day falls inside it, and a showing with a time still falls on its day. So the range must run up to the first day of the next month, not to the last day of this one.

## Questions that lead there

1. In the example, which two titles should come back? Name one of them and the showing that puts it in.
2. Otter Tales was shown on 28 February and on 1 March. Which of those showings counts, and where does the statement draw the edge of the month?
3. Paper Kites was shown at 8 pm on 15 March. On which day does that showing fall, according to the statement?
4. Suppose a film was shown at 23:59:59 on 31 March. Compare the text 2026-03-31 23:59:59 with the text 2026-03-31. Which one is larger, and what does that mean for your upper limit?
5. Look at the flags Y, y, and a value with spaces around a capital Y. Which of these does the statement count as suitable?
6. A film has no flag at all. Does your condition keep it, and should it?
7. A film was shown four times in March. How many rows does your join give for it, and how do you make its title come back once?

## Traps

- **Stopping at the last day.** They end the range at the text 2026-03-31, so late showings on that day drop out. Ask: Is a showing at 23:59:59 on 31 March before or after the text 2026-03-31? Run `month-end-timestamp`.
- **Loose flag matching.** They match the flag with a pattern that ignores case. Ask: Does the statement count a lower-case y as suitable? Run `lowercase-flag`.
- **Loose edges.** They use a start or an end that is off by one day, so midnight on 1 March is lost or midnight on 1 April gets in. Ask: Which day does a showing at 00:00:00 on 1 April fall on, and which month is that? Run `boundary-days`.
- **Repeated showings.** They return one row for every showing, so a busy film repeats. Ask: How many rows does a film with four March showings give in your result? Run `repeated-showings`.

## Prerequisites

- Joining two tables on a shared key.
- Comparing text dates and times in a range.
- Combining conditions with AND in a WHERE clause.
- Removing repeated rows from a result.
