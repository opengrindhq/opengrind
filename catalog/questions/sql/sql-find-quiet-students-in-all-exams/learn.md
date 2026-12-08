## Pattern

Finding the rows that never hit the best or worst value of their group, where ties and small groups change the answer.

## Key insight

For each exam, find its top mark and its bottom mark. A pupil is out if any one of their marks equals one of those. Ties count, so every tied pupil is out. A pupil who sat nothing never comes back at all.

## Questions that lead there

1. In the example, what are the highest and lowest marks in MATH1? Which pupils hold them?
2. Amara sat MATH1 and ENG1. In each of those exams, was she the top or the bottom?
3. Gio sat only SCI1. Is his mark the top, the bottom, or neither?
4. If two pupils share the top mark in an exam, does only one of them count as the top?
5. Think of an exam with just two sittings. Who is the top there, and who is the bottom?
6. Picture a pupil who has no rows in sittings at all. Could any of their marks be the top or bottom of an exam? Should they come back?
7. Once you know which marks count as extremes, how would you find the pupils who never hit one?

## Traps

- **Missing the tie.** They keep one top row per exam, so a tied pupil stays in. Ask: in ART1, who else holds the top mark? Let them run `tied-highest`.
- **Letting small exams pass.** They ignore exams that have fewer than three sittings. Ask: in an exam with two sittings, who is the top and who is the bottom? Let them run `two-only`.
- **Listing everyone not flagged.** They forget that a pupil with no sittings is never flagged. Ask: does Lou have any mark that could be the top of anything? Let them run `sat-nothing`.
- **Forgetting a flat exam.** They treat a pupil in an exam where all marks match as safe. Ask: in MUS1, is anyone above or below Dora's 70? Let them run `all-equal`.

## Prerequisites

- Grouping rows and taking a maximum and a minimum for each group.
- Comparing a value with a set of values from another query.
- Keeping rows that match, or leaving out rows that match, a condition.
- Knowing that a tie means two or more rows share one value.
