## Pattern

Comparing the first and last value in each group, where a group may have only one row.

## Key insight

Improved means the latest exam beats the earliest one, not the best or the lowest. So find the two ends of each pupil's list by date, then compare them. A dip in the middle changes nothing.

## Questions that lead there

1. Take Ama and Maths in the example. List her exams in date order. Which score is first, and which is last?
2. Which score in that list is the highest? Does the question ask about the highest?
3. Ama sits English too. What are her first and last English scores, and should English appear?
4. Cal sits one Science exam. What are Cal's first and last scores, and can a score improve on itself?
5. Dee's Maths scores are 70 and then 66. Does Dee's lowest score matter for the answer?
6. Ed's rows are typed in date order in the example. What would change if they had been typed in a different order?
7. Put the two ends of each pair together. Which pairs are kept, and how many rows does your answer have?

## Traps

- **Comparing with the lowest score.** Ask: "Does the answer depend on the lowest score, or on the latest one only?" Run `dip-in-middle`.
- **Keeping a pupil with one exam.** Ask: "How many exams does a pair need before it can improve?" Run `one-exam-only`.
- **Accepting a tie as a rise.** Ask: "What should happen when the first and last scores are equal?" Run `same-first-last`.
- **Using the row number as the date.** Ask: "What if the rows were typed in a different order from the dates?" Run `out-of-order-dates`.

## Prerequisites

- Filtering groups with GROUP BY and a count test.
- Sorting rows by a date stored as text.
- Comparing two values in the same row.
- The idea that a window can look across the rows of one group.
