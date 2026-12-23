## Pattern

One list per user, and a read that takes only the newest few of each list it needs, then merges them by time.

## Key insight

A feed shows ten posts, so no user can give it more than their own last ten. Any older post has ten newer ones ahead of it from that user alone.

## Questions that lead there

1. Show `question`. After the follow, which posts should user 4 see, and in what order?
2. What is the simplest thing to store, and how would you read a feed from it? Show `scan`, then step through it.
3. In its last read, which post did the walk pass for nothing? What if there were 9,000 like it?
4. How could you store the posts so a read never meets a stranger's post?
5. Now the posts are in separate lists. How do you know which of two users posted first? Show `own-lists`, then step through it.
6. What changes in the lists on a follow, or an unfollow?
7. One user you follow has 10,000 posts. How many of them could be in your feed?
8. So what does a read take from each list, and what does it do with them? Show `last-ten`, then step through it.
9. In that run, could a crossed-out post ever be in the feed? Why not?

## Traps

- **Leaving out your own posts.** Ask whether the feed is only for people you follow. Let them run `trap-own-posts`.
- **Keeping the oldest ten.** Ask which end of the sorted list is the newest. Let them run `trap-oldest-ten`, then show its picture.
- **Sorting by post id.** Ask what an id says about time. Let them run `interleaved-authors`.
- **A reader who follows nobody.** Ask what the scan does when none of the posts are for them. Let them run `large-lonely-reader`.

## Prerequisites

- Hash maps and sets.
- Sorting a list of pairs by the first of the two.
