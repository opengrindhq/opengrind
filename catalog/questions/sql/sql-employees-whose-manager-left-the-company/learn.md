## Pattern

Keeping the rows whose link points at a row that has left the table, with a pay limit on the side.

## Key insight

A lead who has left leaves an id behind that matches no row. A baker with no lead at all is a different case, because NULL means there was never a lead to lose. Test for the missing row on its own, and treat the NULL case separately.

## Questions that lead there

1. In the example, which bakers are paid under 30000? Write their names down.
2. What is in lead_baker_id for Nia? Is that the same as a lead who has left?
3. Pia's lead is 1. Is there a baker 1 in the table, and how would you check that by looking?
4. Quinn's lead is 9. Is there a baker 9? Which of your checks should keep her?
5. What would you need to ask of the table, for one baker's lead, to know whether that lead still has a row?
6. Put the pay limit and the lead check together. Which bakers survive, and in what order should they come back?
7. A baker has no lead and is paid 20000. Should that baker appear? Why or why not?

## Traps

- **Keeping the head baker.** They treat an empty lead as a lead who left. Ask: Does Nia have a lead who left, or no lead at all? Run `head-baker-no-lead`.
- **Letting the pay limit include 30000.** They write at most 30000. Ask: Is 30000 under 30000? Run `exactly-30000`.
- **Keeping bakers whose lead is still there.** They skip the check that the lead's row is gone. Ask: Is Rosa's lead still a row of the table? Run `all-leads-present`.
- **Missing a lone baker.** They filter so hard that one baker is lost. Ask: If the table holds one baker whose lead is missing, what should come back? Run `single-dangling`.
- **Testing against a list that holds NULL.** They compare against the values of the lead column. Ask: What does a membership test give when the list holds a NULL? Run `dangling-in-id-order`.

## Prerequisites

- Filtering rows with WHERE and a numeric limit.
- Matching a column in one row against ids in the same table.
- A NULL is not a value, so a test on it needs its own check.
- Sorting the result with ORDER BY.
