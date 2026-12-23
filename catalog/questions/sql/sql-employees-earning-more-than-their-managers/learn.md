## Pattern

Comparing each row with a related row of the same table. The running example is a crew of five. Ines is at the top and has no lead. Tomas is led by Ines and earns less. Lena and Deepak are led by Tomas: Lena earns more than Tomas, and Deepak earns the same. Omar's lead is not in the table.

## Key insight

A crew member's pay and their lead's pay are on two rows, and a filter sees one row at a time. So read the table twice, once as crew members and once as leads, and pair the rows where the lead's `crew_id` equals the crew member's `lead_id`. Both pays are then on one row, and one comparison finishes the job. Someone with no lead row makes no pair, so they drop out without a test.

## Questions that lead there

1. Look at the crew (picture: crew-table). Who leads Lena, and does Lena earn more than that person? Does it matter what Ines earns?
2. You are reading Lena's row. Which column tells you where to find the lead's pay, and which column do you search for that number (picture: find-lead)?
3. Which crew members get no arrow, and why? What should happen to them?
4. Now both pays are on one row (picture: compare-pay). Which rows pass the test, and what happens to Deepak?
5. Suppose the two columns of the match are swapped (picture: wrong-way). Who is on the left now, and which question does the query answer?
6. Suppose we keep everyone and count a missing lead's pay as zero (picture: fill-zero). Who comes back, and is that true of them?
7. Could we fetch the lead's pay one crew member at a time, with no join (picture: look-up)? What does the fetch give for Ines, and what does the test make of it?

## Traps

- **Keeping people with no lead.** They let in a crew member whose lead row is missing. Ask: "Whom does Ines earn more than?" Let them run `top-boss-alone`.
- **Accepting equal pay.** They write at least as much and keep ties. Ask: "Is equal pay higher?" Let them run `equal-salary`.
- **Counting a missing lead as zero.** They fill the empty pay with 0, so Ines and Omar both beat it. Ask: "What do we know about the pay of a lead who is not in the table?" Let them run `dangling-lead`.
- **Joining the wrong way round.** They pair the rows with the lead on the crew member's side, so leads come back. Ask: "In your joined row, which side is the lead?" Let them run `nobody-earns-more`.

## Prerequisites

- Filtering rows with `WHERE` and a comparison.
- Matching rows of two tables with `JOIN` and a condition after `ON`.
- Giving a table a short name with `AS`.
- Knowing that a comparison with NULL is never true.
