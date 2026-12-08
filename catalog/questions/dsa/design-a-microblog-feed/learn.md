## Pattern

Keep a short recent list per account, then merge only the parts a reader can see.

## Key insight

A feed shows ten posts. Each account can contribute at most its ten newest posts, so a read can ignore everything older. Merging the newest candidates by clock gives the feed.

## Questions that lead there

1. Does a feed ever show more than ten posts?
2. For one account, how many of its posts could a single feed need?
3. What order do posts come in, and how is that order recorded?
4. When a reader loads a feed, which accounts' posts must be looked at?
5. How many candidates does that leave, and how do you pick the newest ten from them?

## Traps

- **Leaving out your own posts.** Ask whether the feed is only for people you follow. Let them run `trap-own-posts`.
- **Keeping the oldest ten.** Ask which end of the list is the newest. Let them run `trap-oldest-ten`.
- **A reader who follows nobody.** Ask what the feed should show when nobody is followed. Let them run `large-lonely-reader`.

## Prerequisites

- Lists and sets, and keeping a list in publishing order.
- Sorting a list of pairs by one of its fields.
