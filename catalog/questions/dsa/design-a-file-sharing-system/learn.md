## Pattern

A small design built from the questions each call asks: a counter with a heap for "the smallest free ID", and the same facts stored two ways, by user and by chunk.

## Key insight

Every freed ID was given out once, so it is below the counter of new IDs. The smallest free ID is therefore the smallest freed one when there is one, and the counter otherwise. For the chunks, a request asks "who owns this chunk?" and a leave asks "what does this user own?". Keep an answer to each, and no call has to ask every user.

## Questions that lead there

1. Show `question`. The first three calls are joins. Which IDs do they return? What does the first request return, and what changes after it?
2. User 1 leaves. What does the next request, for chunk 1, return? Which ID does the join after it get, and which chunks does that user own?
3. What is the least you could store and still answer every call? Show `ask-everyone`, then step through it. How many users does each request ask?
4. Imagine 5,000 users and 5,000 requests. How many looks is that?
5. Take the IDs first. If nobody ever left, how would you find the next free one?
6. Now three users leave, in the order 2, 1, 3. Can a freed ID ever be larger than one that was never given out? So where do you look first?
7. Of the freed IDs, which one do you want? What structure keeps it ready? Show `smallest-free`, then step through it. Why does `next_id` stay still for the first three joins after the leaves?
8. Now the chunks. What would you store so that a request reads one thing only? Show `both-ways` up to the first request. How many rows did it read?
9. Is each user's own set still needed? Step on to the leave. Which chunk rows does it open, and how does it know?
10. What if the leave forgot the chunk rows? Show `old-owner-trap`, and stop before the last request. What should it return, and what will it return?
11. What does each call cost now, and how much is stored?

## Traps

- **Never reusing a freed ID.** Ask: "User 2 has left. Is ID 2 taken?" Let them run `reuse-trap`.
- **Reusing the ID freed last.** Ask: "2, 1 and 3 left, in that order. Which ID comes next?" Let them run `freed-out-of-order`.
- **Leaving the old owner in the chunk sets.** Ask: "Someone new gets ID 1. What do they own?" Let them run `old-id-new-user`.
- **Adding the requester before building the list.** Ask: "Did user 2 own chunk 1 when they asked for it?" Let them run `basic-join-request`.
- **Giving the chunk when nobody owns it.** Ask: "Where would the copy come from?" Let them run `empty-request-no-gain`.
- **Returning owners in the order they got the chunk.** Ask: "ID 1 was reused, so it came last. Where does it go in the list?" Let them run `owners-sorted`.

## Prerequisites

- A heap: a structure that keeps its smallest item in front, and adds an item or removes the smallest in O(log n).
- Your language's heap: `heapq` in Python, `priority_queue` with `greater<int>` in C++, `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- Hash maps whose values are sets.
- Keeping state in a class across several calls.
