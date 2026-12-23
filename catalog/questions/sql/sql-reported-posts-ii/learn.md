## Pattern

An average of shares, one share for each group: first keep one row for each thing being counted, then ask a yes-or-no question of each row, then divide within the group, and average last.

## Key insight

Neither table counts notes. A note can have two flags on one day and two removals. So keep one row for each note on each day it was flagged as spam, and give that row a single yes or no: was this note removed on that day or later? Each day then gets one share, and every day weighs the same in the average.

## Questions that lead there

1. Here are seven flags and four removals. Which notes were flagged as spam on 1 September, and which of those were ever removed? (picture: the-board)
2. Note 10 has two flags on 1 September. How many notes is that, and how would you get one row for it? (picture: one-row-a-note)
3. Note 11 was flagged on two different days. Should both rows stay? And what happens to 2 September? (picture: one-row-a-note)
4. Note 11 was removed on 2 September. Does that answer its flag of 1 September? And its flag of 3 September? (picture: was-it-removed)
5. Note 10 has two removals after its flag. What kind of question gives one answer for it, not two? (picture: was-it-removed)
6. Suppose your test forgets to match the note, or the date. Which rows change? (picture: three-wrong-tests)
7. How do you turn the ones and zeros of 1 September into a share? What would the share be if every flag counted? (picture: share-of-a-day)
8. You have one share for each day. How do you combine them so that every day counts equally? (picture: average-the-days)
9. Why is 3 removed notes out of 5 a different number? And should 2 September come in as 0? (picture: two-wrong-averages)

## Traps

- **Counting every flag row.** A note flagged twice on one day counts as two notes. Ask: "How many times does note 20 count on 1 March?" Let them run `double-report`.
- **Trusting any note's removal.** The test compares only the dates, so another note's removal counts. Ask: "Whose removal is this, and was that note flagged?" Let them run `never-removed`.
- **Counting a removal from before the flag.** The test matches the note and forgets the date. Ask: "Did this removal come before the flag or after it?" Let them run `removed-before-report`.
- **Counting each removal.** A join gives a row for each removal, so a note removed twice counts twice. Ask: "Note 70 has two removals. How many removed notes is that?" Let them run `mixed-days`.
- **Letting quiet days in.** A day with only abuse flags joins the average as 0. Ask: "What is the share of a day with no spam at all?" Let them run `no-spam-day`.
- **One share for all the days.** All removed notes are divided by all flagged notes, so a busy day weighs more. Ask: "How much should a day with three notes weigh against a day with one?" Let them run `busy-and-quiet-days`.

## Prerequisites

- Filtering rows with WHERE, and removing repeated rows with DISTINCT.
- Asking with EXISTS whether another table has a matching row.
- Grouping rows, and counting or adding up within each group.
- Using CASE to turn a test into 1 or 0.
- Comparing two days stored as text in the form year, month, day.
