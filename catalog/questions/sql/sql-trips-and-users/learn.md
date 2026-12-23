## Pattern

A share for each group, when a row counts only if two linked people both pass a test. The running example is a small ferry line: Ada and Cy may sail, and Bo is barred. On 5 February Bo is the passenger of one crossing and the skipper of another.

## Key insight

A crossing counts only when both of its people are unbarred, and the flag is in another table. So look up `people` twice, once for each side, and drop the crossing if either flag is 1. Do it before counting: then the share is right, and a day with nothing left has no row.

## Questions that lead there

1. Look at the two tables (picture: meet). Which crossings on 5 February count, and what share of them was cancelled?
2. A crossing holds only ids (picture: two-lookups). How do you find out whether its passenger is barred? And its skipper?
3. Each crossing now has both flags in its row (picture: both-flags). Which crossings go if you test only the passenger, and which barred person is still there?
4. We want one row for each day (picture: one-row-a-day). Which two numbers do you need for a day, and how does a NULL in `cancelled_by` help you get one of them?
5. One of three counted crossings was cancelled (picture: share). What does SQLite give for 1 divided by 3, and how do you get a decimal?
6. Take the five crossings of 5 February again (picture: missing-test). What share do you get with no test, and with the passenger's test only?
7. The only crossing on 6 February has Bo as its passenger (picture: empty-day). Should that day be in the answer? What about 28 February, where the only crossing went ahead?
8. Could you check the two ids without joining `people` at all (picture: barred-list)?

## Traps

- **Ignoring the barred people.** They count every crossing of the day. Ask: "Bo is barred, and is a passenger on 5 February. Does that crossing count?" Let them run `banned-passenger`.
- **Checking one side only.** They test the passenger but not the skipper. Ask: "What if the barred person is the skipper?" Let them run `banned-skipper`.
- **Reporting a day with nothing counted.** A day where every crossing has a barred person comes out with a 0. Ask: "Should 14 February be in the answer, when none of its crossings counts?" Let them run `only-banned-day`.
- **Dividing whole numbers.** Every share below 1 comes out as 0. Ask: "One crossing out of three was cancelled. What does your division give?" Let them run `thirds-and-sixths`.

## Prerequisites

- Joining two tables on a column, and giving a table a short name in a query.
- Grouping rows, then counting and adding within each group.
- Dividing one count by another and rounding the result.
- NULL: it is tested with `IS NULL` or `IS NOT NULL`.
