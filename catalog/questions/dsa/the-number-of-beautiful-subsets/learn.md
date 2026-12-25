## Pattern

Dynamic programming along separate lines: split the numbers so that clashes stay inside a line, count each line, then multiply.

## Key insight

Only numbers exactly k apart clash, and those share a remainder when divided by k. In order along one remainder's line, a value can be blocked only by the value just before it. So two counts are enough: groups without the last value and groups with it.

## Questions that lead there

1. Show `question`. Which of these numbers can't be in a group together?
2. How would you count the groups with no cleverness at all? Show `every-group`, then step through it.
3. What happens to the number of columns when one more number joins the list?
4. Take one number `x`. Which numbers could ever clash with it?
5. What do `x`, `x + k` and `x + 2k` have in common? Show `lines`, then step through it.
6. 4 and 8 are in the same line, and k is 2. Do they clash?
7. Go along one line. What must you know about the groups so far before you add the next value? Show `walk`, then step through it.
8. The value 2 is there twice. In how many ways can you pick it?
9. One line allows 10 picks and the other allows 2. How many whole groups is that? Show `multiply`, then step through it.
10. Which one of those groups must not be counted?

## Traps

- **Treating a repeated value as one choice.** Ask: "If 2 is in the list twice, how many non-empty groups can you make from its two positions?" Let them run `duplicate-trap`.
- **Clashing with any value in the same line.** Ask whether two values 4 apart clash when k is 2. Let them run `gap-trap`.
- **Counting the empty group.** Every line's total includes picking nothing. Ask what is left if every line picks nothing. Let them run `single-value`.
- **Letting a clashing value join every group so far.** Ask which groups already hold the value it clashes with. Let them run `repeat-clash`.

## Prerequisites

- Counting the subsets of a list.
- Remainders, and grouping values by a key.
- Carrying a total along a list in one pass.
