## Pattern

One pass over a list of lists. The outer loop numbers the rows, and the inner loop counts inside one row.

## Key insight

A book's letter depends only on how many books come before it in its own author's row. So the count starts again at 0 for every author, and every line can be written in its final order.

## Questions that lead there

1. Show `question`. Which part of a row is the name, and which parts are books?
2. Which count runs through all the authors, and which one starts again?
3. Could you write all the numbered lines first and add the books later? Show `slip-in`, then step through it.
4. What happens to the lines already written each time a book goes in?
5. In what order does the input already hold the names and books? So where could each new line go?
6. What decides whether a book gets A or B? Show `in-order`, then step through it.
7. Where does `position` go back to 0, and which line of code does that?
8. What if one letter counter served the whole output? Show `carried-on`, then step through it.
9. What does the inner loop do for an author with no books?
10. How do you get from `position` to a letter in your language?

## Traps

- **Letters that carry on from one author to the next.** Ask where the counter is created, and how often. Let them run `same-name-twice`.
- **Numbering the authors from 0.** Ask what the first line of the answer should be. Let them run `min-one`.
- **Counting the name as a place.** The name sits at place 0 of the row, so the first book sits at place 1 and can come out as B. Let them run `min-one`.
- **Skipping an author with no books.** The author still gets a line and a number. Let them run `only-names`.
- **Finding an author's number by searching for the row.** Two equal rows both give the first one's number. Let them run `same-name-twice`.

## Prerequisites

- A loop inside a loop.
- Adding items to the end of a list.
- Turning a small number into a letter with character codes.
