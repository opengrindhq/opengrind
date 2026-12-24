## Pattern

Group items with a hash map, using a key that is the same for every item that belongs together.

## Key insight

A shift moves every letter by the same amount. So the number of letters forward from the first letter to each other letter, going round from z to a, never changes. Those steps, in order, are the same for every shift of a string and for no other string. One lookup then finds the group.

## Questions that lead there

1. Show `question`. How can you tell that ace and bdf belong together? What about ace and xzb?
2. How would you build the groups with no cleverness at all? Show `compare`, then step through it.
3. Why is it enough to compare a string with the first string of a group?
4. How many shifts did each cross cost, and what did it tell you about the next group?
5. When you shift ace, every letter changes. What stays the same?
6. How many letters forward is it from x to b? How do you work that out from their places, 23 and 1?
7. Show `walk`, then step through it. What do the two strings have in common?
8. If two strings have the same steps, why must one be a shift of the other?
9. Show `lookup`, then step through it. How many groups does each string look at now?
10. What if we only subtract, and leave results below zero? Show `below-zero`, then step through it. Why did one group split?

## Traps

- **Forgetting to go round from z to a.** Ask: "What does your code give for the step from b to a?" Let them run `wrap-pair`.
- **Checking only the last letter.** Ask: "Must the middle letters match too?" Let them run `gap-trap`.
- **Joining the steps with no separator.** Ask what the steps 1 and 11 look like when joined, and then 11 and 1. Let them run `keys-run-together`.

## Prerequisites

- Maps from a key to a list of values, and what a lookup costs.
- Turning a letter into a number from 0 to 25.
- The remainder after dividing by 26, and what your language does when the number is below zero.
