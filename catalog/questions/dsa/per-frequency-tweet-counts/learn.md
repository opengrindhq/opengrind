## Pattern

A hash map from each name to its own times, kept in order, and binary search for the two ends of each chunk.

## Key insight

When a name's times are in order, the posts of one chunk sit side by side. So a count is the distance between two places in the list, and no post in between has to be read.

## Questions that lead there

1. Show `question`. Where does each chunk begin and end, and which posts does no chunk count?
2. How would you answer the query with no cleverness at all? Show `scan`, then step through it.
3. The third chunk has no posts. How many posts did we read to find that out?
4. How many reads is that for 5,000 posts and 1,667 chunks?
5. What would have to be true of the list for one chunk's posts to sit side by side?
6. Posts don't arrive in time order. Where should a new time go? Show `keep-order`, then step through it.
7. The time 110 is recorded twice. What should the list hold after the second one?
8. Now take one chunk. Which two places in the list tell you its count? Show `stretches`, then step through it.
9. In `stretches`, what does it mean when both arrows point at the same time?
10. How do you find each place without walking along the list?
11. In the last step of `stretches`, why is 260 not counted?

## Traps

- **Letting the last chunk run its full length.** Ask where the period ends. Let them run `last-chunk-stops-at-end`: a post at 45 is counted in a period that ends at 30.
- **Adding each new time at the end of the list.** The searches then run on a list that is out of order. Let them run `example-1`, where 65 arrives after 130.
- **Stopping at the first time equal to the chunk's end.** A post on the last second belongs to the chunk, so the second place is the first time after it. Let them run `boundary-times`.
- **Starting chunks at round minutes.** Chunks begin at the start time. Let them run `chunks-start-at-start-time`.
- **Keeping each time only once.** Two posts at one second are two posts. Let them run `duplicate-times`.
- **Leaving out the end time when cutting chunks.** A period can be one second long. Let them run `single-tweet`.

## Prerequisites

- Hash maps, and inserting into the middle of a list.
- Binary search for the first value that is not smaller than a target.
