## Scan the whole history on each read

Keep every post in one list in the order it was published. For a read, walk the list from the newest post back, keep the posts written by the reader or by someone they follow, and stop once ten are found. This is easy to write and correct. The trouble is a reader whose accounts are quiet: the walk can pass through every post ever written before it finds ten. That makes each read O(P), where P is the number of posts so far.

## Each account's last ten posts, merged on read

Give every post a clock value that rises with each publish, and keep each account's posts in order. Only the newest ten of each account can appear in any feed, so a read takes the last ten posts of the reader and of each account they follow. Those candidates are sorted newest first, and the first ten are returned.

On the first example, user 4 posts 20 at clock 1, and user 9 posts 30 at clock 2. After user 4 follows user 9, the candidates for a read by user 4 are (1, 20) and (2, 30). Sorted newest first they are 30, then 20, so the feed is [30, 20].

A publish costs O(1), and follow and unfollow cost O(1) each. A read costs O(f log f), where f is the number of accounts it reads, and it never touches posts beyond the last ten of each account.
