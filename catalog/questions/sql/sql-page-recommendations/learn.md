## Pattern

Offering a person new items that the people linked to them already have. The running example is a small choir: singers 1 and 2 are friends, singers 3 and 1 are friends, and singer 4 has no friends. Page 11 is liked by two friends of singer 1.

## Key insight

A friendship row names its two singers in either order, so read it from both ends. Then every friend's page is an offer. Drop an offer when the page is anywhere among the singer's own pages, and list each page once.

## Questions that lead there

1. Look at the two tables (picture: two-tables). Who are singer 1's friends, and which of their pages are new to singer 1?
2. Take `first_singer` as the singer and `second_singer` as the friend (picture: friend-list). Which friend does singer 1 lose, and which page goes with that friend? How would you get them back?
3. One friendship is stored in both orders. How many times should each of its two pairs be in the friend list (picture: friend-list)?
4. Now each friend's pages are needed (picture: pages). Which column of the friend list matches `singer_id` in `page_fans`? Why does singer 4's page reach nobody?
5. Some offers are pages the singer already likes (picture: own). What would you look for in `page_fans` to find them?
6. Singer 2 likes pages 10 and 11, and a friend offers page 10 (picture: compare). What goes wrong if you keep the offer when it differs from one of singer 2's pages?
7. Page 11 comes to singer 1 from two friends (picture: once). What do the two rows look like once the friend column is gone, and what should happen to them?
8. The offers and `page_fans` have the same two columns (picture: except). Could one step remove both the liked pages and the repeats?

## Traps

- **Reading one column of the links.** They take the friend from `second_singer` only. Ask: "Singer 6 is stored first and singer 5 second. Which page does singer 5 get?" Let them run `one-direction-link`.
- **Repeating a page that several friends like.** The page comes back once for each friend. Ask: "Three friends like the same page. How many rows does the singer get for it?" Let them run `shared-page`.
- **Keeping a page the singer already likes.** They list every friend's page. Ask: "Singer 1 likes page 40, and so does their friend. Should it be offered to singer 1?" Let them run `already-liked`.
- **Comparing with one own page at a time.** They join the singer's own pages and keep an offer that differs. Ask: "Singer 2 likes pages 10 and 11. Does page 10 differ from one of them?" Let them run `small-circle`.

## Prerequisites

- Joining two tables on a column.
- Putting the rows of two queries together, and removing repeats.
- A query inside `WHERE` that checks whether a row exists.
- Naming a query with `WITH` and reading from it.
