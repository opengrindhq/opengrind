## Pattern

Prefix counts: store how often each letter has appeared after every position, then subtract two stored rows to count any range. Here they are taken over the string folded in half.

## Key insight

Fold the string, and each column is a pair that must match. A fixed letter tells the range across from it which letter it owes. What the two ranges have left must be the same letters, and neither may owe a letter it does not hold.

## Questions that lead there

1. Show `question`. In the first query, which positions can change, and which can't?
2. Which position must match position 1? How would you lay the string out so that matching letters sit together?
3. Show `fold`, one stage at a time. In a column with one plain letter, what must the other side be?
4. What about a column that no range covers? And one that both ranges cover?
5. Once each range has paid what it owes, what must be true of the letters left?
6. Show `walk`, then step through it. Why does the third query fail, when only one position left the green range?
7. In the first example, each range is one letter, and the two sit across from each other. Nothing is owed. Why is it still false?
8. How many columns is that for 100,000 letters and 100,000 queries?
9. What does the walk add up over a stretch of columns? Does any of it change between queries?
10. Show `running`, then step through it. What does the row after three columns count?
11. You want only the columns from 1 to 3. Which two rows do you need? Show `two-rows`, then step through it.
12. How do you count the mismatches that at least one range covers, without counting any twice?
13. Show `ledger`, then step through it. In the last query both sides have equal counts. What is wrong with them?

## Traps

- **Comparing only the letters left.** Equal counts can both be below zero. Ask what a count of minus one means. Let them run `left-range-lacks-letter`.
- **Not comparing the letters left at all.** Ask what the shared columns are filled with. Let them run `two-different-letters`.
- **Skipping the columns no range covers.** The letters left can be equal while two fixed letters differ. Let them run `random-binary-small`.
- **Charging a range for the shared columns.** The letter across from it is not fixed there. Ask who decides that letter. Let them run `example-4`.
- **Counting shared mismatches twice.** Then the total never fits, and a true query comes out false. Let them run `example-2`.
- **Turning the second range around wrongly.** Its last position, `d`, becomes its first column, `n - 1 - d`. Let them run `example-4`.
- **Walking the columns for every query.** It is correct but too slow. Let them run `mirror-text-large`.

## Prerequisites

- What a palindrome is, and which positions mirror each other.
- Counting letters in an array of 26.
- Subtracting two running totals to get the total of a range.
