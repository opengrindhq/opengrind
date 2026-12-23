## Pattern

Finding the rows that overlap another row of the same group, when each row is a stretch of time.

## Key insight

Two shifts share time when each one starts before the other one ends. For each shift, search the table for a different shift of the same baker that passes this test. Whether the search finds one shift or five, the shift gets a single 1. Adding those up for each baker gives the count, and a baker with only zeros still has a row.

## Questions that lead there

1. Look at the lines on the clock. Which of Nia's shifts share time with another of Nia's, and why does Omar get 0? (picture: shifts)
2. Take shift 3. Shifts 2 and 4 both miss it. How is the reason different for each? (picture: time-test)
3. How would you write those two reasons as tests on the starts and ends, and which shift passes both? (picture: time-test)
4. Now search the whole table for Omar's shift 5. The time test passes for three rows. Which of them should count? (picture: search)
5. What must you check besides the times, and why use the id to tell a shift from itself? (picture: search)
6. Shift 1 finds two others. How much should it add to Nia's count? (picture: flags)
7. How do you turn the flags into one row for each baker, and what does Omar's row say? (picture: flags)
8. What changes if the test uses `<=`? What if you ask only whether another shift starts during this one? (picture: wrong-tests)
9. Join each shift to the shifts it overlaps instead. Why does counting rows give Nia one too many? (picture: joined)
10. Every joined row has an id for its own shift. How do you count each shift once and leave out those with no partner? (picture: joined)
11. What happens to Omar if that join keeps only the rows with a partner? (picture: inner-join)

## Traps

- **Counting shifts that touch.** The test lets a shift start at the moment another ends. Ask: "How many minutes do Dee's first two shifts share?" Let them run `endpoint-touch`.
- **Missing the shift inside.** A shift counts only when another starts during it. Ask: "Does anything start during Hal's short shift? Does it share time with the long one?" Let them run `nested-shift`.
- **Meeting itself.** The search does not leave out the shift it is for. Ask: "Ola has one shift. What did the search find for it?" Let them run `one-shift`.
- **Mixing the bakers.** The search never checks the baker. Ask: "Whose shift does Omar's early shift share time with?" Let them run `two-bakers-one-day`.
- **Counting pairs.** Each overlap adds one, so a shift with two overlaps counts twice. Ask: "How many joined rows does Max's middle shift have?" Let them run `chain-overlap`.
- **Losing a baker.** A plain join drops shifts with no partner. Ask: "Where is Rhea in your result?" Let them run `no-overlap-baker`.

## Prerequisites

- Comparing times stored as text in one fixed format.
- Reading the same table twice in one query, under two names.
- Grouping rows and adding up a column in each group.
