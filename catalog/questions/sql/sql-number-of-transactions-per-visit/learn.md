## Pattern

Counting the matching rows for each base row, then counting how many base rows share each count, including counts that nobody has.

## Key insight

Start from the visits, so every visit stays in the answer even with no purchases. Count each visit's purchases, then list every count from zero up to the largest one, so a count that no visit has still shows as zero.

## Questions that lead there

1. In the example, how many visits are there, and how many purchases does each one have?
2. Visit 3 has no purchases on its day. Does it appear anywhere in your answer, and under which count should it appear?
3. Which purchases belong to visit 1? Use both the member and the day.
4. If a member checks in twice on the same day, do the purchases of that day belong to one visit or to both?
5. Once each visit has a count, how would you find how many visits had each count?
6. The example has no visit with three purchases. Should a count of 3 appear in your answer, and where would that row come from?
7. Suppose the counts you have are 0, 1 and 2, but the largest count is 4. What would your answer need to show for 3 and 4, and what could you use to make sure no count is skipped?

## Traps

- **Dropping visits with no purchases.** They join visits to purchases with a plain join, so the zero rows vanish. Ask: "What does a visit with no matching purchase give when you join it? Does it still have a row?" Run `visits-without-sales`.
- **Counts nobody has.** They list only the counts that some visit has, so a missing count is skipped instead of showing zero. Ask: "Should a count that no visit has appear in the answer, and with what visit count?" Run `count-gap`.
- **Merging same-day check-ins.** They reduce the check-ins to one row per member and day, so two visits become one. Ask: "If one member checks in twice on the same day, how many visits are there?" Run `same-day-visits`.
- **Matching purchases on the day alone.** They match a purchase to any visit on that day and forget the member. Ask: "Does another member's purchase on the same day belong to this visit?" Run `stray-sales`.

## Prerequisites

- Joining one table to another while keeping rows that have no match.
- Grouping rows and counting each group.
- Generating a list of numbers inside a common table expression.
- Sorting a result with ORDER BY.
