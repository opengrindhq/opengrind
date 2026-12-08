## Pattern

Counting the child rows under each parent, where some parents have no children and the table stores some records more than once.

## Key insight

Start from a distinct list of top-level posts so no post is lost. Attach only the comments made directly on each post, counting each comment once by its item id. A post with nothing attached keeps a count of 0.

## Questions that lead there

1. In the example, which records are posts, and how can you tell? Which comments were written on post 1?
2. If you start from the comment rows and match each one to its post, what happens to a post that has no comments?
3. If one comment record is stored twice, how many comments is that really? Should it add 1 or 2 to its post's count?
4. Suppose a new comment 20 replies to comment 10. Is comment 20 a comment made directly on a post?
5. Think of a post nobody has commented on. Which rows of the table bring that post into the answer, and what count should it show?
6. Could you begin with the list of posts, attach each post's comments, and then count? What must be true of the list of posts before you attach anything?
7. When you count the comments on a post, what do you count: rows or distinct comment ids? Why does the answer depend on that choice?

## Traps

- **Dropping empty posts.** They start from the comments and lose any post nobody answered. Ask: "Post 4 has nobody commenting on it. Which rows does it need to match, and does such a match exist?" Run `no-comment-post`.
- **Returning nothing when no post has comments.** They match posts to comments with an inner match, so a table whose only post is uncommented returns no rows at all. Ask: "The table has one post and nobody has commented on it. What should the result show, and what does an inner match return?" Run `single-post`.
- **Counting repeated records.** They count rows, so a comment stored twice adds two to its post. Ask: "If one comment record is stored twice, how many rows does its post get from it?" Run `duplicate-records`.
- **Replies counted as post comments.** They group every record that has a parent by that parent id. Ask: "A reply's parent is a comment's id. Can that id ever be a post?" Run `reply-to-comment`.

## Prerequisites

- Joining one table to another so that unmatched rows are still kept.
- Counting rows with COUNT and knowing what it does with NULL values.
- Removing repeated rows with DISTINCT.
- Filtering rows with IS NULL and IS NOT NULL.
