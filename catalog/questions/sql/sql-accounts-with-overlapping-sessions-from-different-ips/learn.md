## Pattern

Joining a table to itself to find two time spans of one owner that overlap, with a condition on the pair. The running example is one evening with four viewers and two addresses. Viewer 21's two sessions cross. Viewer 22 has the same times, but on one address. Viewer 23 logs out on one address at the second of the login on the other. Viewer 24 leaves an hour between them.

## Key insight

Two sessions miss each other in only two ways: the first closes before the second opens, or the second closes before the first opens. Rule out both, and they share a moment. So each must open no later than the other closes, and equal times count. The address test compares the two sessions of a pair. It also drops a session paired with itself.

## Questions that lead there

1. Look at the evening (picture: evening). Which viewers would you flag, and which two sessions show it?
2. The two sessions to compare sit on two rows. How can one row hold both (picture: pair-up)? Which joined rows hold the same session twice?
3. In how many ways can two sessions share no moment (picture: share-a-moment)? What must be true of the four times to rule out each way?
4. Run only the first test on viewer 24's sessions, both ways round (picture: share-a-moment). Which row still passes?
5. Viewer 23 closes one session at the second the other opens (picture: same-second). Should they count as overlapping? Which viewer changes in the last table if equal times fail?
6. On time alone, viewers 22 and 24 have rows too (picture: two-addresses). Why is each there, and which single test removes both?
7. How many rows does viewer 21 have now, and how many should the answer have (picture: once)?
8. For viewer 11, do we need every partner of a session, or only to know whether there is one (picture: any-partner)? How many rows are left for that viewer, and how many should the answer have?

## Traps

- **One time test.** They check only that one session opens before the other closes. Ask: "Viewer 12 leaves one address and logs in at another a minute later. Does your test let that pair through one way round?" Let them run `no-match`.
- **Strict times.** They compare with less-than, so two sessions that meet at one second are missed. Ask: "Viewer 7 closes one session at the second the other opens. Is there a second that both hold?" Let them run `touching-boundary`.
- **Any overlap.** They keep two overlapping sessions without comparing the addresses. Ask: "Viewer 8 has two overlapping sessions. Which two addresses did they come from?" Let them run `same-device-overlap`.
- **A row for each pair.** They return the joined rows as they are. Ask: "Viewer 11 has five overlapping pairs. How many rows does your query give, and how many should there be?" Let them run `repeated-viewer`.

## Prerequisites

- Joining a table to itself under two aliases.
- Putting several conditions after `ON`.
- Comparing times stored as text in one fixed format.
- Removing repeated rows from a result.
