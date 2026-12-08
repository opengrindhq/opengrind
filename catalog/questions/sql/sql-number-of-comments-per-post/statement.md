A forum keeps every record in one table, `submissions`. Each row is one record. `item_id` names the item the record is about, and it is never NULL. A repeated record can appear more than once, with the same `item_id` and `parent_id`, and it still describes one item.

`parent_id` is NULL for a top-level post. For a comment, `parent_id` is the `item_id` of the post it was written on. A reply to a comment has `parent_id` equal to the `item_id` of that comment, not of a post.

Return one row for each top-level post: its `post_id`, which is its `item_id`, and its `comment_count`, the number of distinct comments made directly on that post. A reply to a comment is not made directly on the post, so it is not counted. Comments are never listed as posts. A post with no comments gets a `comment_count` of 0. A post that appears in more than one record still appears once. If the table is empty, the answer has no rows.

## Output

Two columns, `post_id` and `comment_count`, one row for each top-level post, ordered by `post_id` ascending. Each `post_id` appears once, so there is only one possible order.
