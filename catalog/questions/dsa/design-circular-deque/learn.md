## Pattern

A circular buffer: a fixed row of slots, with the slot of the front item and the number of items held, where a slot past either end goes around to the other end.

## Key insight

Items only have to move if the front must stay at place 0. Let the front move instead. The deque is then the `size` slots that start at `head`, and a slot freed at one end can be filled from the other.

## Questions that lead there

1. Show `question`. Which ends can an item join and leave from?
2. What is the simplest thing to store the items in? Which end of it is easy to change?
3. What happens to the other items when you add at the front? Show `shifting`, then step to `insert_front(4)`.
4. Why do they have to move? What if the front didn't have to be at place 0?
5. If the items stay put, what must you remember to find the front, the rear and the next free slot?
6. The front is in slot 0 and you add at the front. Which slot is before it? Which sum gets you there?
7. Now show `fixed-slots`, then step through it. Before each add, ask for the slot.
8. The rear item leaves, then a new item joins at the front. Can it use the same slot? Look at `insert_front(3)`.
9. When every slot is taken, what is in the slot just before `head`? Show `lost-item`, then step through it.

## Traps

- **Adding at the front of a full deque.** The slot before the front holds the rear item, so it is lost. Let them run `insert-when-full`.
- **Reading the rear without going around.** After the front moves on, the sum for the rear can pass the last slot. Let them run `rear-across-wrap`.
- **Reading an empty deque.** A removed number is still written in its slot. Let them run `rear-after-emptying`.
- **Using `head + size` for the rear item.** That is the slot after it. Let them run `single-element`.

## Prerequisites

- Arrays and index arithmetic.
- The remainder operation, `%`.
