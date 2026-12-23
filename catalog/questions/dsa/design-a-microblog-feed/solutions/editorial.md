## Scan the whole history on each read

A feed is only ten posts long, but any of the posts ever written might belong in it. Who the reader follows can change between two reads.

The simplest way is to keep every post in one list, in the order they were published. To read a feed, walk back from the newest post. Keep each post written by the reader or by someone they follow, and stop at ten.

The picture below runs the first example, one call per step. Watch the last read: after the unfollow, it still has to walk past post 30 to reach post 20.

<figure data-figure="scan"></figure>

It is correct, because the walk meets the newest posts first. The trouble is a quiet reader. Someone who follows nobody and never posts makes the walk pass every post ever written, on every read. With P posts so far, that is O(P) steps for one feed. With 9,000 posts and 20,000 reads, it adds up to 180 million.

## Each account's last ten posts, merged on read

The scan is slow because it reads posts by people the reader doesn't follow. So give each user a list of their own posts, and open only the lists that matter: the reader's, and one for each user they follow.

Split up like this, the lists no longer say which of two users posted first. A clock fixes that. It goes up by one with each publish, and every post is stored with its value.

The picture below runs the same calls. Watch what follow and unfollow change: only the set, never a post.

<figure data-figure="own-lists"></figure>

One list can still be very long. But a feed shows ten posts, so **no list can ever give more than its own last ten.** Any older post already has ten newer ones ahead of it, from that user alone.

So a read takes the last ten posts of each list as candidates. It sorts them by clock, newest first, and keeps the first ten.

The picture below shows that read on the fourth example, one list at a time. Watch the long list: its two oldest posts are crossed out before anything is sorted.

<figure data-figure="last-ten"></figure>

### Why nothing is missed

A post in the true feed has at most nine newer posts among all the lists the reader sees. So it has at most nine newer ones in its own list, which puts it in that list's last ten. Every post of the true feed is therefore a candidate, and the sort puts them at the front.

### Two traps

The first is cutting at the wrong end. Sort oldest first, keep the first ten, and the newest posts are the ones thrown away. The picture below shows it on a user with eleven posts.

<figure data-figure="oldest-ten-trap"></figure>

The second is forgetting the reader. A feed holds their own posts too, so the reader's id joins the set of lists to open. If user 3 follows user 4, and each has posted once, user 3's feed has two posts.

### Cost

Publish, follow and unfollow each take O(1) time on average: one append, or one change to a set. A read of f lists gathers at most 10 × f candidates and sorts them, which is O(f log f). It no longer matters how many posts exist.

Each post and each follow is stored once. With P posts and E follows, the space is O(P + E).
