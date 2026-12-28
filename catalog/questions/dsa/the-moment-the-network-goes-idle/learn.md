## Pattern

Breadth-first search for the distance of every server from one start, then a small formula for each server.

## Key insight

Every copy of a server's message takes the same time, so only its last send matters. That send is the last multiple of its patience strictly before the first reply lands. The distance and the patience give it directly, with no clock to play.

## Questions that lead there

1. Show `question`. How many links is server 4 from the master, and how long until its first reply lands?
2. Show `one-server` with the first message only. The patience is 2. What does the server do while it waits?
3. Show the resends. Does a copy that is already on its way stop when the first reply lands?
4. At second 6 the patience has run out again. Does the server send? Now show the last send.
5. So when does the last reply of this server land? Which two numbers did you need?
6. How would you write the last send with a division, so that a send at exactly second 6 is left out?
7. Every server needs its distance. In what order could you visit the servers, so that the first distance you write is the shortest? Show `walk`, then step through it.
8. When server 2 looks at server 3, why does nothing change?
9. Show `last-replies`, then step through it. Before the last step, guess: does server 5, the farthest, finish last?
10. The last reply lands at second 10. Why is the answer 11?

## Traps

- **Sending once more as the reply lands.** Ask: "The reply is in at the start of this second. Is the server still waiting?" Let them run `trap-boundary`.
- **Checking only the farthest server.** Ask whether a nearer server could keep sending for longer. Let them run `example-4`.
- **Using the distance as the round trip.** Ask how the reply gets back. Let them run `example-2`.
- **Stopping at the last reply.** Ask whether the network is idle in the second a reply reaches a server. Let them run `single-link`.
- **Going deep first to get distances.** Ask whether the first way found round a ring has to be the shortest. Let them run `six-cycle`.

## Prerequisites

- Neighbor lists: for each server, the servers one link away.
- A queue, where the first in is the first out.
- Whole-number division, which rounds down here.
