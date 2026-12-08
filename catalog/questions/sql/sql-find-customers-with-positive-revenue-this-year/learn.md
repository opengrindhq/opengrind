## Pattern

Filtering rows to one year and one amount test, then listing the member ids that pass.

## Key insight

Each member has at most one row for 2025. A row counts only when its year is 2025 and its amount is strictly above zero, so both tests go on the same row in one WHERE clause.

## Questions that lead there

1. In the example, which members should be listed? Name one and say which row shows it.
2. Member 2 had 60 in 2024 and minus 15 in 2025. Which of those two rows decides whether member 2 is listed?
3. Is minus 15 more than zero? What does that say about member 2?
4. Member 3 earned 300 in 2023 only. Does any row for member 3 fall in 2025?
5. Suppose a member has exactly zero in 2025. Should that member appear, and why?
6. What must one single row satisfy before its member can go into the answer?
7. How would you write those two checks so that one row must pass both at once? What is left to do before the output is right?

## Traps

- **Zero counted as positive.** They keep a member whose 2025 amount is exactly zero, using a test that allows zero. Ask: 'Member 1 has exactly zero in 2025. Should they appear in the answer?' Run `zero-in-target`.
- **Year forgotten.** They test the amount but not the year, so a positive 2024 or 2026 row brings a member in. Ask: 'Member 1 earned in 2024 only. Which year does your filter read?' Run `other-year-only`.
- **Refunds treated as revenue.** They keep a member whose 2025 amount is negative because it is not zero. Ask: 'Is a negative total positive revenue?' Run `negative-in-target`.
- **Tiny amounts.** They test only that the amount is not zero, so a tiny negative amount slips in. Ask: 'What happens to an amount of minus 0.001 in your filter?' Run `boundary-value`.

## Prerequisites

- Filtering rows with WHERE.
- Comparison operators, including strictly greater than and greater than or equal.
- Combining two conditions with AND.
- Sorting a result with ORDER BY.
