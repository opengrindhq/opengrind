## Pattern

One pass over a grid, keeping one number for each column. Each entry is held against its own column's number, and raises it or leaves it alone.

## Key insight

A column's width depends only on its own entries. So you never need the earlier counts again, only the largest of them: the width so far. The count is of written characters, so the minus sign is part of it.

## Questions that lead there

1. Show `question`. Why does -4 fill two boxes, when 5 fills one?
2. Look down column 0. Which entry is the widest, and is it also the largest number?
3. How can code count the characters of an entry without treating the minus sign as a special case?
4. Suppose you wrote down the count for every entry. What would you then do with each column of counts?
5. You have read two entries of a column. Which of their counts can you forget, and why?
6. What should each column's number be before anything is read? Why can't that starting number end up in the answer?
7. Show `scan` and step through it. Before each step, ask whether the bottom row will change.
8. At the step that reads 12, the count equals the width so far. What should happen?
9. Show `sign-dropped` and step through it. Which column comes out wrong, and why does the other one come out right?

## Traps

- **Dropping the minus sign.** Ask: "How many characters do you type to write -99?" Let them run `sign-trap`.
- **Giving 0 no characters.** A loop that divides by ten stops at once on 0. Ask: "What does your loop count for the entry 0?" Let them run `single-cell`.
- **Reading only the first row.** Ask: "Which row holds the widest entry of column 0?" Let them run `example-1`.
- **Comparing the numbers, not their counts.** The largest number need not be the widest entry. Ask: "Which is wider, 5 or -99?" Let them run `sign-trap`.

## Prerequisites

- Walking a grid with two nested loops, row by row.
- Turning an integer into text and taking the text's length.
- Finding the largest number in a list in one pass.
