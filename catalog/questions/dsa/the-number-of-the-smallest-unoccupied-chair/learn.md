## Pattern

A simulation of events in time order, where the state to keep is "which resources are free right now" and "when each one frees up".

## Key insight

Only the smallest free chair matters for each arrival. A chair becomes free at a known moment, so you can file each seated friend by leaving time and move them into a free pool as time passes. Two ordered pools answer both questions without scanning.

## Questions that lead there

1. If you handle friends in arrival order, what does a new friend need to know?
2. How would you find the empty chair with the smallest number if you had to look at every chair? What does that cost when many friends overlap?
3. Once a friend has left, does that friend ever matter again? Does the chair?
4. Which of the friends currently seated will free a chair first? How could you find out without checking all of them?
5. What if a friend leaves at the very moment another arrives? Which order of events does the statement allow?

## Traps

- **Same-moment reuse.** A friend who leaves at the exact time another arrives frees the chair. Let them run `two-friends-tie`.
- **Counting the seated friends.** The number of friends in the room is not the chair number. Let them run `seated-count-trap`.
- **Freeing only one chair.** Several friends can leave before one arrival, and all their chairs count. Let them run `two-freed-at-once`.
- **Never reusing a chair.** Opening a new chair every time wastes the free ones. Let them run `reuse-after-leave`.

## Prerequisites

- Sorting a list of pairs by one field.
- A heap or priority queue, and what it gives you quickly.
- Simulating events in order of time.
