## Pattern

Comparing two named rows of one table, then reporting the result of each requested comparison.

## Key insight

Each check names two stations, so it needs both bike counts at once. Read the count for the left name and the count for the right name on the same row, then apply the operator text. Equal counts make the strict operators fail and the equal operator pass.

## Questions that lead there

1. In the example, check 1 asks whether Alder has more bikes than Birch. Where do you find Alder's count, and where do you find Birch's?
2. Check 2 names Dune and Birch. If you look up one name in the stations table, how many counts do you get back?
3. Can one lookup of stations give you both counts for a check? What would you need to do to get the second count onto the same row?
4. Once both counts sit on the same row, what does the operator text tell you to compare?
5. Imagine Dune held 2 bikes too, like Birch. What should a greater-than check return for them, and what should an equal check return?
6. If a check names the same station on both sides, what does each side read? What does a greater-than check give then?
7. How would you produce the text 'true' or 'false' for each operator, using the two counts you now have?

## Traps

- **Ties passing a strict test.** They treat greater-than as at least, so equal counts pass. Ask: "If two stations hold the same number of bikes, should a greater-than check hold?" Run `ties-and-zero`.
- **Sides swapped on less-than.** They compare the right count with the left one on less-than checks. Ask: "On a less-than check, which count should be the smaller one, the left or the right?" Run `mixed-operators`.
- **One count reused for both sides.** They read a station once and reuse its count for the other name. Ask: "When Sage sits on the right of one check and the left of another, does each check still read its own partner's count?" Run `shared-station`.
- **A station against itself.** They expect an error or a false result when both names are the same. Ask: "What is Oak compared with Oak, and does Oak equal itself?" Run `same-station-both-sides`.

## Prerequisites

- Joining one table to another on a shared column.
- Using the same table under two different names in one query.
- Comparing numbers with greater-than, less-than and equals, including negative numbers.
- Returning a text value for each row based on a condition.
