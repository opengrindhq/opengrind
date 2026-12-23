## Pattern

Counting the children of each parent when both sit in one table, some parents have no children, and some records are stored twice.

## Key insight

The posts decide which rows come back, so start from a list of posts, each once. Attach the comments, each once, and keep a post even when nothing matches it. Then count comment ids, not rows, so a post with no comments shows 0.

## Questions that lead there

1. Seven records are in the table. Which are posts, which are comments, and which is neither? (picture: meet)
2. If we group the comments by their parent and count them, which ids get a row? Is each one a post? (picture: by-parent)
3. Post 8 is missing from that result. At which moment did it go, and what should decide which rows come out? (picture: by-parent)
4. Post 7 is stored twice, and its comments fill three records. If we match every post record to every comment record, how many pairs does post 7 have? (picture: doubled)
5. What would you do to the posts and to the comments before matching them, so that each item counts once? (picture: once-each)
6. Now match the two lists. Which comment finds no post, and is that right? (picture: match)
7. Post 8 matches nothing. What does a plain join do with it, and what would you want instead? (picture: match)
8. After the join, post 8 has one row. What does counting the rows give, and what could you count to get 0? (picture: count)
9. Could you get each post's number without a join, by asking one small question for each post? What is a count over no records? (picture: per-post)

## Traps

- **Letting the comments pick the rows.** They group the comments by their parent, so a comment with a reply is listed as a post. Ask: "Is the parent of every comment record a post?" Let them run `reply-to-comment`.
- **Counting repeated records.** They match the raw records, so a repeated post or comment is counted again. Ask: "If a post is stored twice, how many times does each of its comments match?" Let them run `duplicate-records`.
- **Losing the post with no comments.** They use a plain join, which keeps only posts that match. Ask: "Which comment would post 4 pair up with?" Let them run `no-comment-post`.
- **Counting the row instead of the comment.** They keep the empty post but count its rows, so it shows 1. Ask: "What is in the one row that this post has after the join?" Let them run `single-post`.

## Prerequisites

- Joining a table to another, or to itself, and what a join does with a row that has no match.
- Grouping rows and counting within each group.
- NULL: how to test for it, and that a count of a column skips it.
- Removing repeated rows with DISTINCT.
