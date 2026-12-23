## Pattern

Numbers for each group where some use every row and some use only the rows that pass a test: group every row, and put the test inside each count and sum.

## Key insight

The month and the country alone decide which groups exist. A test in WHERE removes attempts before the groups form, so the numbers for all attempts shrink and a group with nothing approved disappears. Inside a count or a sum, the same test only chooses what is added. A sum with nothing to add is NULL, so it needs a 0 put in its place.

## Questions that lead there

1. Here are seven attempts to pay. For Britain in March, how many attempts were there, how many were approved, and what do the amounts add to each way? (picture: attempts)
2. One attempt is at 23:59:59 on 31 March and the next is at 00:00:00 on 1 April. Which month is each in, and what part of the text tells you? (picture: month-cut)
3. Suppose you keep only the month number. What happens to January 2025 and January 2026? (picture: year-kept)
4. Sort the attempts into groups by month and country. How many groups are there, and where do the attempts with no known country go? (picture: pairs)
5. What would you lose by first removing the attempts with no country? (picture: known-only)
6. Now try WHERE for the approved numbers. Which of the four numbers go wrong, and which group has no row? (picture: approved-first)
7. We keep all seven attempts this time. What could you write beside each one, so that counting and adding use only the approved ones? (picture: test-inside)
8. Ireland's only attempt was declined. What does its approved count give, what does its approved sum give, and what should both show? (picture: test-inside)
9. Read the final rows in order. Why does the row with no country come first in March? (picture: answer)
10. Another way writes 0 for each declined attempt. Why does Ireland's sum not need mending there? (picture: zero-each)

## Traps

- **Testing for approved in WHERE.** The declined attempts are gone before the groups form, so the numbers for all attempts are too small and a group can vanish. Ask: "Which attempts does your count of all attempts still see?" Let them run `mixed-groups`.
- **Dropping the unknown country.** A filter keeps only the known countries, so a group is lost. Ask: "Where do the attempts with no card country go in your result?" Let them run `null-country`.
- **An empty approved total.** The sum has no approved amount to add, so it comes out NULL. Ask: "What should April show when every attempt was declined?" Let them run `only-declined-month`.
- **Forgetting the year.** The groups use the month number, so two Januaries become one. Ask: "Are January 2025 and January 2026 the same month?" Let them run `same-month-two-years`.

## Prerequisites

- Grouping rows by two columns, and counting or adding up within each group.
- Using CASE to give a value that depends on a test.
- NULL: a count of a column skips it, and so does a sum.
- WHERE runs before GROUP BY.
- Taking the year and month from a time stored as text.
