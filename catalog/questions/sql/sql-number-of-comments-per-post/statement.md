A forum keeps its posts and comments in one table, `submissions`. Each row is one record about the item `item_id`.

- A top-level post has a `parent_id` of NULL.
- A comment on a post has that post's `item_id` as its `parent_id`.
- A reply to a comment has that comment's `item_id` as its `parent_id`.

Some records are stored more than once, with the same `item_id` and `parent_id`. They describe one item, so count it once.

For each top-level post, find the number of different comments made directly on it. Replies to comments do not count. A post with no comments has a count of 0.

## Output

Two columns: `post_id`, the post's `item_id`, and `comment_count`. One row for each top-level post, in ascending order of `post_id`.
