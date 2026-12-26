## Pattern

Group items by a key in one pass, keep a small record for each group, then check each record once.

## Key insight

Every ring names its rod, so one pass can keep notes for all ten rods together. A rod's record needs only a yes or no for each color. A repeated color changes nothing.

## Questions that lead there

1. Show `question`. What do the two characters of a ring tell you?
2. With no cleverness at all, how would you find out whether rod 1 has all three colors? And the other nine rods?
3. How many times does that read the string? What is wasted on each reading?
4. If you read the string only once, what do you have to keep for each rod?
5. Does it matter how many rings a rod holds, or which came first?
6. Say red is worth 1, green 2 and blue 4. Which colors make 5? Which make 7? Can two different sets of colors make the same number?
7. Show `one-pass`, then step through it. Before each step, ask which box fills and what the record becomes.
8. A second blue ring lands on a rod that has blue. What should its record do, and what goes wrong if you add 4 again? Let them answer, then show `repeat-color` and step through it.
9. After the last ring, how do you get the answer from the ten records?
10. Would counting the rings on each rod be enough? Let them guess, then show `count-rings` and step through it. Which box never fills?

## Traps

- **Counting rings, not colors.** Ask: "Can a rod hold three rings and still miss a color?" Let them run `three-rings-not-three-colors`.
- **Dropping the last ring.** Ask: "Does your loop read the final pair of characters?" Let them run `last-ring-completes`.
- **Adding a repeated color again.** Ask: "What does the record hold after two red rings on the same rod?" Let them run `repeat-colors-one-rod`.

## Prerequisites

- Reading a string two characters at a time.
- A list with one place for each rod.
- What "or" does to the bits of a number. Three yes-or-no values for each rod work just as well.
