## Pattern

A queue can only be read from the front, so the first K elements have to be pulled out and put back in a different order. A last-in, first-out store does that reversal.

## Key insight

Take the first K elements off the front and keep them in the order they came out. Put them back in the opposite order, then add the rest of the queue after them. Each element moves only a fixed number of times.

## Questions that lead there

1. Which elements change position, and which keep their order?
2. If you take the first K off the front one at a time, what order do you get them in?
3. What order do you need to add them back in, to make the group reversed?
4. What should happen to the elements after position K?
5. Where does each of them go once the group is back in the queue?

## Traps

- **Reversing the whole queue.** Ask what should happen to the elements after K. Let them run `k-zero`.
- **Reversing one element too few.** Ask how many elements the group holds. Let them run `k-two-pair`.
- **Putting the rest in front.** Ask which element should be at the front of the answer. Let them run `rest-first-trap`.
- **Forgetting the rest.** Ask what happens to elements after position K when you build the answer. Let them run `rest-untouched`.

## Prerequisites

- Queues: add to the back, remove from the front.
- Stacks: last in, first out.
