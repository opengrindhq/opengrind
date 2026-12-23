## Pattern

Keep one whole row from each group of copies, chosen by a rule.

## Key insight

The email decides which rows are copies, and the smallest roster_id decides which copy stays. Number the rows of each email from the smallest id up, and the row to keep is always number 1. One filter then does the rest, and each kept row stays whole.

## Questions that lead there

1. Look at the roster (picture: roster). How many rows should the result have, and how do you know?
2. Suppose we keep only the emails that appear once. Who is left, and who is missing? (picture: once-only)
3. Each email has to keep one row. If we keep the copy that was typed first, which id stays for Ada? Is it the one we want? (picture: typed-first)
4. Bea's row comes out right with that rule. Why is that luck? (picture: typed-first)
5. We want to compare each row only with the rows that share its email. What splits the rows that way, and what puts the smallest id at the top? (picture: numbered)
6. Count down each list, starting again at the next. Which number does the row we want always get? (picture: numbered)
7. Why can the filter on that number not sit in the same SELECT that computes it? Where does it go? (picture: first-places)
8. Now two people share one email, and one of them has a second email. What goes wrong if we number the rows by name? (picture: name-or-email)
9. A shorter query groups by email and takes the smallest id and the smallest name. Which row of the table does it return for the shared email? (picture: mixed-row)

## Traps

- **Dropping every repeated email.** The candidate keeps only emails that appear once. Ask: "Pip signed up three times with one email. How many rows should Pip have in the result?" Let them run `three-copies`.
- **Keeping the first copy typed.** The candidate takes whichever copy comes first in the table. Ask: "Ada's id 8 was typed before id 6. Which one does the question ask for?" Let them run `ids-out-of-order`.
- **Grouping by name.** The candidate treats rows with one singer_name as copies. Ask: "Sam has two emails. Should Sam lose a row?" Let them run `shared-address`.
- **Building a row from two.** The candidate groups by email and takes the smallest of each column. Ask: "Your result says id 5 is Ana. Who is on row 5 of the table?" Let them run `shared-address`.

## Prerequisites

- Filtering rows with WHERE.
- Grouping rows, and why a group collapses them to one row.
- What a window function is, at least in outline.
- Reading one query from another with WITH.
