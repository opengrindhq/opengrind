## Pattern

Comparing each row with a related row in the same table, and keeping the rows where the comparison holds.

## Key insight

Each crew member is matched to their lead, and the two pays are compared. A crew member with no lead, or a lead who is missing, has nothing to compare, so that pair is dropped.

## Questions that lead there

1. In the example, who should be in the result? Name each one and the lead you compared them with.
2. Ines has no lead. What would she have to be compared with, and should she be in the result?
3. Ruth's lead is Ines. Where do you find Ines's pay while you are reading Ruth's row?
4. Suppose a crew member's lead_id matches no row. What would the comparison give, and what should it give?
5. Tomas and Ines are compared on pay. If both earned 2400, would Tomas belong in the result?
6. How could one row carry both a crew member's pay and their lead's pay?
7. Which pairs pass the test, and how many rows is that?

## Traps

- **Dropping or keeping the top boss.** They either lose the crew member with no lead or keep them by mistake. Ask: "What does a comparison with nothing give you for Ines?" Let them run `top-boss-alone`.
- **Accepting equal pay.** They write at least as much and keep ties. Ask: "Is equal pay higher?" Let them run `equal-salary`.
- **Trusting a missing lead.** A lead_id that matches no row is treated as zero pay. Ask: "What pay does the table give the lead who is not there?" Let them run `dangling-lead`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- The idea of a lookup, where one row is matched to another row in the same table.
- A comparison with an empty value is neither true nor false.
- Reading a table where one column can be empty.
