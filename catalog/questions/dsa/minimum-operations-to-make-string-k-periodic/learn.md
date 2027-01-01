## Pattern

Split positions into independent groups, then count each group once and keep its most frequent allowed letter.

## Key insight

Positions `k` apart must end equal, so each group becomes one letter. Its cost is the group's size minus how many characters already hold that letter.

## Questions that lead there

1. Show `question`. If position 0 ends as some letter, which other positions must hold that letter too?
2. Show `columns` with only the lines of k. What does "repeats every k characters" mean for a character and the one below it?
3. So how many different letters can one column end with? Now show the tinted columns. Does one column's letter limit another's?
4. How would you find the cheapest letter for one column, with no cleverness? Show `every-letter`, then step through it.
5. With 20,000 characters and 20,000 entries in `letters`, how many comparisons is that? What work is done again and again?
6. A column has 10 characters and 4 of them are `a`. What does it cost to make them all `a`?
7. So what is enough to know about a column? Show `count-once`, then step through it.
8. In column 1 the most common letter is `x`. Why can't we keep it?
9. What does a column cost when none of its letters is allowed?

## Traps

- **Keeping the most common letter without checking the list.** Ask whether that letter may be in the finished text. Let them run `letters-trap`.
- **Assuming every column has the same size.** Ask how long the last column is when `k` doesn't divide the length. Let them run `already-periodic`.
- **Taking `k` neighbours as a group.** Ask which position must equal position 0. Let them run `banana-k1`.
- **Charging nothing for a column with no allowed letter.** Ask whether its characters can stay. Let them run `all-equal-foreign`.

## Prerequisites

- Counting items with a hash map or an array of 26 counters.
- Stepping through a string `k` positions at a time.
