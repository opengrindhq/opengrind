## Pattern

A queue of recent times for each user, and a min-heap of user IDs with lazy deletion: check the front only when you need it, and pop it if it no longer qualifies.

## Key insight

A user can start qualifying only at their own bid, but can stop at any moment. So add a user to the heap at their bid, and let the check at the front find out that they stopped.

## Questions that lead there

1. Show `question`. At time 5, which of user 7's bids still count? Who qualifies?
2. What is the simplest way to get both answers right for every bid? Show `recount`, then step through it.
3. How many bids does that read if all 200,000 fit in one window?
4. For one user, how could you keep the count up to date without reading everything again?
5. Now the smallest qualifying ID. What goes wrong if you keep a list of users who reached `k`? Show `never-removed`, then step through it.
6. When can a user start qualifying? When can they stop? Which of the two do you always see?
7. Which one ID on the list do you need to trust at each bid? What keeps the smallest in front?
8. How do you find out that the front user has stopped qualifying? Show `front-check`, then step through it.
9. At time 13, user 5 no longer qualifies but is still in the heap. Why is that harmless?
10. User 2 was popped at time 10. How do they get back in?
11. Show `whole-stream`. How many pushes and pops can there be in all?

## Traps

- **Never taking a user out.** Their bids grow too old while someone else bids. Let them run `stale-qualifier-trap`.
- **Keeping a bid that is exactly `w` seconds old.** The rule is less than `w`. Let them run `exact-window-edge`.
- **Pushing each user only the first time they qualify.** A popped user can qualify again. Let them run `example-4`.
- **Popping at most one user per bid.** Several in front can be out of date at once. Let them run `example-4`.
- **Counting every bid at the current time.** Later bids with the same time don't exist yet. Let them run `same-user-same-time`.

## Prerequisites

- Looking up a value by its key in a hash map.
- A queue: add at the back, remove from the front.
- What a heap offers: the smallest item in front, and O(log n) to add an item or remove the front one.
