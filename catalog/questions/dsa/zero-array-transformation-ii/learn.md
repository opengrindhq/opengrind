## Pattern

Find the smallest count that works, where a larger count is never worse.

## Key insight

One more query never lowers what a position can lose. So "are k queries enough?" turns from no to yes at most once, and one check in the middle settles a whole side. Each check stays quick by recording only where each query starts and where it has ended.

## Questions that lead there

1. Show `question`. Look at one position on its own. What is the most it can lose, and when can it reach zero?
2. How would you find the smallest count with no cleverness at all? Show `one-more-query`, then step through it.
3. How much work is that when every query covers the whole array?
4. If a count of queries works, does one more ever break it? If a count fails, can a smaller one work?
5. So what does one check in the middle tell you? Show `halve-counts`, then step through it.
6. When `mid` works, why does it stay in the range? When it fails, why does it go?
7. What does the search end on if even all the queries are not enough? What should you check first?
8. Now make one check quick. Read one query's row from left to right. Where does its amount change?
9. What if you write only those two changes? Show `two-writes`, then step through it.
10. How do you get back what each position can lose? Show `walk-total`, then step through it.

## Traps

- **Comparing only totals.** Ask: "Does a large total help a position that no query covers enough?" Let them run `one-cell-short-trap`.
- **Never checking all the queries.** Ask: "Which count does your search end on when none works?" Let them run `no-coverage`.
- **Off by one in the answer.** Ask: "If you used only the first query, how many queries did you use?" Let them run `single-cell-trap`.
- **Starting the search at one.** Ask: "What should the answer be if the array is already all zeros?" Let them run `already-zero`.
- **Ending a query one position early.** Ask: "Does the last position of a query still lose its amount?" Let them run `ends-early-trap`.

## Prerequisites

- Searching over a yes-or-no question that changes at most once.
- Running totals over an array.
- Reasoning about a single element on its own.
