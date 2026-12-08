Choir members can be friends with each other, and they like pages on the choir noticeboard.

Each row of `singer_links` is one friendship. `first_singer` and `second_singer` are the two singers in it. A friendship is stored in either order, so the pair 1 and 3 may appear as a row with 3 first and 1 second. The same pair may also appear in both orders, and that is still one friendship. Neither column is ever NULL.

Each row of `page_fans` says that one singer likes one page. Both columns are filled in, and a singer likes a given page at most once.

A friend of a singer is any other singer who shares a friendship row with them, whichever column that other singer is in.

For each singer, find every page that at least one of their friends likes and that the singer does not already like. Each such page is listed once for that singer, even if several friends like it. A singer with no friends gets no rows.

## Output

Two columns, `singer_id` and `page_id`, with one row for each singer and page pair found above. Sort the rows by `singer_id` in ascending order, then by `page_id` in ascending order. Each singer and page pair appears once.
