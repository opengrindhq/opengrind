## Pattern

Matching rows in two linked tables, then averaging each group of matches.

## Key insight

A join keeps only the pairs that match on both sides. A shoot with no pairs never forms a group, so it never comes back. A crew member who works on two shoots forms one pair on each, so their years count in both averages.

## Questions that lead there

1. Run your query on the example. Which shoots come back, and which shoot is missing?
2. What does the missing shoot have in the staffing table?
3. Quiet Farm has one crew member. What is the average for it, and does that make sense?
4. Tobi works on two shoots. In how many averages does Tobi's experience appear?
5. Suppose two crew members both have six years. Should both count in the average?
6. If three crew have 3, 3 and 4 years, what should the sum divided by the head count give, and what does your query return?
7. Should a shoot with no crew appear in the answer? What does the statement say?

## Traps

- **Keeping shoots with no crew.** They make sure every shoot comes back, so an empty shoot shows up. Ask: "What is the average of a shoot with no crew rows?" Run `no-staff-shoot`.
- **Averaging distinct years.** They drop repeated years before averaging. Ask: "Should two crew with the same years both count?" Run `repeated-years`.
- **Dividing whole numbers.** They divide a whole-number sum by a count and lose the fraction. Ask: "What type of number comes back when you divide two whole numbers?" Run `rounding-case`.

## Prerequisites

- Joining two tables on a shared key.
- Grouping rows and taking an average per group.
- Rounding a number to a set number of decimal places.
