## Pattern

Listing new items for a person, taken from the people linked to them, without repeating what they already have.

## Key insight

A friendship may be stored in either order, so it has to be read from both ends. Then every friend's page is either new to the person or already theirs. Drop the ones already theirs, and drop repeats, before the output.

## Questions that lead there

1. Pick singer 1 in the example. Who are their friends? Look at both columns of singer_links, not just one.
2. The row for singer 3 and singer 1 names 3 first. Would a query that reads only the first column still find that friendship?
3. Which pages do singer 1's friends like between them? Does any page come from more than one friend?
4. Which of those pages does singer 1 already like?
5. Singer 2 is friends with singer 1. Which page does singer 1 offer singer 2, and why is it left out?
6. What should happen to singer 4, who has no friendship rows at all?
7. Once you have every friend pair in both orders, which single step removes the pages already liked and the repeats?

## Traps

- **Reading one column of the links.** They take each friendship from the first column only. Ask: Is singer 6 a friend of singer 5 in your result? Let them run `one-direction-link`.
- **Counting a friendship twice.** The same pair stored in both orders makes the friend count twice. Ask: How many times does singer 2 show up as a friend of singer 1 in your query? Let them run `both-directions-stored`.
- **Repeating a page liked by two friends.** The page comes back once for each friend who likes it. Ask: If two friends like the same page, how many rows does the singer get for it? Let them run `shared-page`.
- **Keeping a page the singer already likes.** They list every friend's page. Ask: Singer 2 already likes page 40. Should it come back for singer 2? Let them run `already-liked`.
- **Forgetting the singer with no friends.** They add rows from nothing. Ask: What does your query return for a singer with no friendship rows? Let them run `isolated-singer`.

## Prerequisites

- Joining two tables on one column.
- Reading a pair that is stored in two columns.
- Removing repeated rows from a result.
- Filtering out rows that a second table already has.
