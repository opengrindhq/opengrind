## Pattern

Breadth-first search with a condition: a box can be found long before it can be entered, so it waits until its key arrives.

## Key insight

To open a box you need two things: the box itself, and a way in. They can arrive in either order. So whenever a key or a box arrives, check whether the other one is already here. The second to arrive is the moment the box becomes ready.

## Questions that lead there

1. Show `question`. Which boxes do you hold at the start, and which of them can you open?
2. Open that box. What came out, and which of those things can you use right now?
3. How would you find every box with no cleverness at all? Show `sweeps`, then step through it. Before each step, ask which boxes will open.
4. After the first sweep, both cells of box 1 are blue but it hasn't been opened. Why?
5. Look at the grid of looks. How many of them opened a box?
6. What if you looked at each box only once, when you found it? Show `dropped`, then step through it.
7. You hold a locked box. What is the one thing that can change that?
8. You hold a key but not its box. What are you waiting for now?
9. So when is the only time a box needs checking? Show `arrivals`, then step through it. Before each step, ask which boxes join the queue.
10. At the end, why are boxes 3 and 6 still shut?

## Traps

- **Throwing away a locked box because its key isn't here yet.** Ask: "What happens to box 1 when its key turns up later?" Let them run `lost-key-trap`.
- **Forgetting a key whose box isn't here yet.** The check on a new box looks only at whether it is unlocked. Ask: "You found key 5 before box 5. Does box 5 open when it arrives?" Let them run `both-orders`.
- **Opening a box as soon as its key arrives, without holding the box.** Ask: "Where is box 6 when you get its key?" Let them run `both-orders`.
- **Adding a box to the queue twice.** Ask: "Box 4 holds the key to box 0. What should that key do?" Let them run `both-orders`.

## Prerequisites

- Lists of true and false values used as marks, one for each box.
- A queue: add at the back, take from the front.
- Breadth-first search on a plain graph.
