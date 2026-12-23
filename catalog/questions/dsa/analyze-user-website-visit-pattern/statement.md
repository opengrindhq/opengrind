You get three lists of the same length: `username`, `website` and `timestamp`. Entry `i` says that user `username[i]` opened page `website[i]` at time `timestamp[i]`. The entries are already in time order, and no two have the same time.

A pattern is a list of exactly three pages, and the same page may appear more than once. A user matches a pattern when they opened its first page, later its second, and later still its third. They may open other pages in between.

Find the pattern that the most different users match. A user counts once for a pattern, however many times they match it. If several patterns tie, return the one that comes first in dictionary order: compare the first pages, then the second, then the third.

Return the pattern as a list of three page names.

The picture below shows the fourth example, one column for each visit. Ann and Bob match `ads, blog, cart`. Kim and Bob match `blog, blog, cart`.

<figure data-figure="question"></figure>

## Constraints
- `n` is the length of all three lists.
- `3 <= n <= 50`
- Each username and each page name is 1 to 10 lowercase English letters or digits.
- `0 <= timestamp[i] <= 10^9`
- The timestamps are strictly increasing.
- At least one user has at least three visits.
