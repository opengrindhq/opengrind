Each author is a list of strings. The first string is the author's name. The rest are that author's book titles, in order.

Return a list of lines. Go through the authors in order. For each author, add a line with the author's number, starting at 1, then a dot, a space and the name, like `1. Ada`.

Then, for each of that author's books, in order, add a line with a capital letter, a dot, a space and the book title. The letters start at A for each author. An author with no books gets only the numbered line.

Names and books never contain spaces. Accented or other non-English letters may appear.

## Constraints

- `1 <= authors.length <= 1000`
- `0 <= number of books per author <= 26`
- Each name and each book is between 1 and 20 characters long, with no spaces.
