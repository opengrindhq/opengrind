Choir members can be friends, and they like pages on the choir noticeboard.

Each row of `singer_links` is one friendship between `first_singer` and `second_singer`, two different singers. The two can be in either order: the friendship of singers 1 and 3 may be stored with 3 first. The same friendship may also be stored in both orders.

Each row of `page_fans` says that the singer `singer_id` likes the page `page_id`. A singer likes a page at most once. No column in either table is ever NULL.

For each singer, find the pages that at least one of their friends likes and that the singer does not like yet. List a page once for a singer, however many friends like it. A singer with no such page gets no rows.

## Output

Two columns, `singer_id` and `page_id`. Order the rows by `singer_id` ascending, then by `page_id` ascending.
