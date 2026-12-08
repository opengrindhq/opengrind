You get three lists of the same length: `username`, `website` and `timestamp`. Entry `i` says that user `username[i]` opened page `website[i]` at time `timestamp[i]`. The timestamps are strictly increasing, so the entries are already in time order.

A pattern is a list of exactly three pages. A user matches a pattern when they opened its first page, later opened its second page, and later still opened its third page. Other visits in between don't matter. The three pages in a pattern may repeat.

Find the pattern that the most different users match. If several patterns tie for the most users, return the one that comes first in dictionary order, comparing the first pages, then the second, then the third. Return it as a list of three page names. It is guaranteed that at least one user has at least three visits.

## Constraints
- `n` is the length of all three lists.
- `3 <= n <= 50`
- Each username and each page name is 1 to 10 lowercase English letters.
- `0 <= timestamp[i] <= 10^9`
- The timestamps are strictly increasing.
- At least one user has at least three visits.
