## Collect distinct minutes per user

One entry of the log can't tell you if it matters. User 3 acts in minute 10, and that may be a new active minute. Or it may be a repeat of an entry far back in the log.

The simplest way takes one user at a time. Read the whole log, collect that user's different minutes, and count them. Then do the same for the next user. It is correct, but 10,000 users and 10,000 entries make 100 million reads, and most of them are of somebody else's entries.

Each entry names its own user, though. So one pass over the log is enough, if every user has a place to keep the minutes seen so far.

That place is a set, a collection that holds each value once. Adding a minute that is already in it changes nothing. A hash map finds the right set: it stores a value under a key and finds it again in about one step. Here the key is the user and the value is their set.

The picture below reads the fourth example this way. Watch user 3, who acts three times. Minute 10 comes back after two other entries, and the row doesn't grow.

<figure data-figure="gather"></figure>

Now the size of each set is that user's number of active minutes. The question asks it the other way round: for each number, how many users have it? So go through the users once. For each one, add 1 to the item of the answer that stands for their number.

The answer's first item is for 1 active minute, and it sits at index 0. So a user with `count` active minutes belongs at index `count - 1`.

<figure data-figure="tally"></figure>

Items that no user reaches stay at 0, so the answer always has `k` items. No index goes past the end, because `k` is at least the largest count.

### Why it's correct

Every entry puts its minute in its own user's set, so no active minute is missed. A set keeps one copy, so none is counted twice. Each user then has exactly one size and adds 1 to exactly one item.

The usual mistake is to count entries instead of minutes. In `repeat-minute-trap`, user 7 acts three times in minute 3. The picture below shows the wrong count go up to 3.

<figure data-figure="every-action"></figure>

Another mistake is to keep one set for everybody. Two users can act in the same minute, and it counts for both of them. In `same-minute-everyone`, three users share minute 4, and each has 1 active minute.

### Cost

Let `L` be the number of entries. Each one takes about one step, to find the set and add the minute. There are at most `L` users to go through, and the answer has `k` items. That is O(L + k) time. The sets hold at most `L` minutes in all, so the extra space is O(L), besides the answer itself.

The C++ code uses a map and sets that keep their items in order. Each step then takes O(log L), so its total is O(L log L + k).
