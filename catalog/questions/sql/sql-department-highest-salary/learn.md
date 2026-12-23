## Pattern

Keep the rows that hold the top value of their own group, where a group can have a tie, one row or no rows.

## Key insight

Compare each nurse's pay with the top pay of that nurse's own ward. One top for the whole table is the wrong figure for most wards, and a list of every ward's top forgets which ward each figure belongs to. Comparing the pay, not picking a row, keeps every tie.

## Questions that lead there

1. Cleo Dunn and Eli Ford are paid the same. Why should only one of them come back? (picture: tables)
2. Say we keep the nurses who earn the highest pay in the whole table. Which ward ends up with nobody? (picture: whole-table)
3. Now take the top pay of each ward, and keep any nurse whose pay is in that list. Who gets in and shouldn't? (picture: any-top)
4. When we decide on Cleo, which rows of nurses should the top pay come from? How can the inner query know that? (picture: own-ward)
5. Eli is the only nurse in Ward Birch. Which rows does the inner query keep, and what is their top pay? (picture: alone)
6. Each nurse now has their own ward's top pay beside them. Which rows stay, and what happens to the tie? (picture: filter-and-name)
7. Suppose we sort each ward by pay and take the first nurse. Who is missing in Ward Oak? (picture: first-in-ward)
8. If we start from the wards and keep all of them, what does Ward Quay give? (picture: from-wards)
9. How could every nurse get their ward's top pay beside them without an inner query for each one? (picture: window-top)

## Traps

- **One top pay for the whole table.** They find the highest pay of all the nurses and compare everyone with it. Ask: "What is the best pay in Ward Birch, and does anyone there earn the figure you compare with?" Let them run `mixed-wards`.
- **Any ward's top pay.** They list the top pay of each ward and keep every pay found in the list. Ask: "Cleo Dunn's pay is in your list. Which ward did that figure come from?" Let them run `pay-tops-another-ward`.
- **One nurse for each ward.** They sort a ward by pay and take the first row, which loses a tie. Ask: "How many nurses in Ward Oak are on its top pay?" Let them run `tied-top-pay`.
- **Needing a colleague.** They look for another nurse in the ward on the same pay or less, so a nurse who works alone is lost. Ask: "Who does your test compare Gus Mabe with?" Let them run `single-nurse-ward`.
- **Keeping a ward with no nurses.** They start from the wards and keep the ones with no match. Ask: "What does Ward Quay put in full_name and weekly_pay?" Let them run `empty-ward`.

## Prerequisites

- Filtering rows with `WHERE`.
- Joining two tables on a shared key.
- Finding the highest value of a group.
- A query inside another query, at least in outline.
