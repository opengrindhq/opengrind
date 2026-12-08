## Pattern

Picking the rows that hold the top value inside each group, where a group can be small or empty.

## Key insight

Each nurse is compared only with the nurses of their own ward. The top pay is a fact about one ward, so one figure for the whole table is the wrong yardstick. Ties mean more than one nurse can hold the top.

## Questions that lead there

1. In the example, who is the top earner of Ward Oak? Who is the top earner of Ward Birch?
2. What is the highest weekly pay across the whole nurses table? Would that figure help you for Ward Birch?
3. For Ward Birch, what would you compare Eli Ford's pay against to decide that Eli is the top earner?
4. Ward Elm has no nurses. Should it appear in the answer, and what would its row hold?
5. Suppose two nurses in one ward earned the same top pay. How many rows does that ward give you?
6. Describe the test for one nurse in words. Does it need anything beyond that nurse's own ward?
7. For a ward with only one nurse, what does your test compare that nurse against?

## Traps

- **Picking one nurse per ward.** They keep a single row for each ward and miss the ties. Ask: "How many nurses in Ward Oak share the top pay in your result?" Let them run `tied-top-pay`.
- **Needing a colleague to compare with.** They compare each nurse with another nurse, so a lone nurse drops out. Ask: "What does your test compare Gus Mabe with?" Let them run `single-nurse-ward`.
- **Keeping a ward with no nurses.** They left join from the wards and keep the unmatched ward. Ask: "What does Ward Quay add to your result, and what is in its full_name and weekly_pay columns?" Let them run `empty-ward`.
- **Using one top pay for the whole table.** They take the highest pay across all wards. Ask: "Could Ward Birch ever have a nurse matching that figure?" Let them run `mixed-wards`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Matching rows of one table to rows of another with a join.
- The idea that a group is a set of rows that share a value.
- Knowing that an empty group gives no rows at all.
