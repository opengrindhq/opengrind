## Totals per creator, then the best video

Popularity belongs to a creator, but the list holds videos. One creator's videos can be scattered anywhere in it. And the answer isn't the creator. It is the id of one of their videos.

The simplest way is to take one creator at a time and read the whole list for them. Add up their views, and note their best video. That is correct, but the list is read again for every creator. If 100,000 videos come from 100,000 creators, that is 10 billion reads.

Each video belongs to one creator only. So one read of the list is enough, if every video goes straight to its own creator's record. A hash map does that: it finds the entry for a name in one lookup, without reading the others.

We keep two facts for each creator:

- `total`, the sum of their views so far.
- `best`, the position of their best video so far. Best means the most views, then the smallest id.

The picture below reads the fourth example, one video at a time. Watch the ids. One is crossed out as soon as another video by the same creator beats it, but its views stay in the total.

<figure data-figure="read-once"></figure>

Three ids are left at the end, one for each creator. Views are compared first, and ids only on a tie. Video `h` comes before `w` in the alphabet, but it has fewer views, so `w` stays.

### Pick the winners last

A total can grow until the last video is read. So the highest total is only known after the whole list. Then we check every creator against it, because several can share it.

<figure data-figure="pick-winners"></figure>

The most-viewed video, `b`, was made by zoe, who is still not reported. Ranking creators by their biggest video would get this wrong. Stopping at the first winner would lose raj.

### Why it's correct

Each video adds its views to one total, once, so every total is the true sum. For the best video, take any two by the same creator. One of them has more views, or the same views and a smaller id. The loser can't be the answer whatever comes later, so forgetting it is safe. The one still kept at the end has beaten or matched all the others.

The usual slip is to compare only the views. On `tie-break-trap`, ann's videos `z` and `b` both have 4 views. Keeping the first one reports `z`, but the answer is `b`.

A creator's first video must be stored even when it has 0 views. Starting everyone at a best of 0 and waiting for something higher leaves kim with no video in the third example.

### Cost

Each video takes a few lookups and one comparison of short ids, and then each creator is checked once. That is O(n) time. The two maps hold one entry for each creator, at most `n`, so it is O(n) space.

One creator can reach 100,000 videos × 100,000 views, which is 10 billion. That doesn't fit in 32 bits, so C++ and Java keep the totals in 64-bit integers.
