You have a row of books. Book `i` has `pages[i]` pages. Split the row into `students` runs of neighbouring books, one run for each student, so that every book belongs to exactly one run and every student gets at least one book. The books stay in their order.

<figure data-figure="question"></figure>

A student's total is the sum of the pages in their run. Return the smallest value that the largest total can have.

If there are more students than books, no split is possible. Return `-1` in that case.

## Constraints

- `1 <= len(pages) <= 10^4`
- `1 <= students <= 10^4`
- `1 <= pages[i] <= 10^5`
