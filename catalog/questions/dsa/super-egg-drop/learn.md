## Pattern

A search for the smallest number that is enough. Fix the number of drops, count the floors they can settle, and look for the first count that reaches `n`.

## Key insight

The first drop splits the tower in two. Below it is what one drop and one egg fewer can settle. Above it is what one drop fewer can settle with the same eggs. So the tallest tower for a number of drops is the sum of the two, plus the floor tested.

## Questions that lead there

1. Show `question`. How many places can `f` be, in a tower of 4 floors?
2. With one egg, which floor is safe to drop from first? Why not a higher one?
3. With two eggs and 6 floors, you drop from floor `x`. Which floors are left if the egg breaks, and with how many eggs? What if it survives?
4. Which of those two outcomes do you have to count? Show `first-drop`, then step through it. At the last step, why does floor 3 win?
5. How much work is that for 10,000 floors?
6. Turn it around. With 2 drops and 2 eggs, how tall a tower can you settle? What must be true of the floors below the first drop, and of those above it?
7. Show `one-more-drop` and step through it. At each step, where do the blue floors come from? Where do the orange ones come from?
8. Show `which-drops-break`. Can two places for `f` have the same breaks? How many ends have one break, and how many have two?
9. If 5 drops are enough, what do you know about 6? Show `halve-counts`, then step through it.

## Traps

- **Halving the floors every time.** Ask: "The egg broke, and it was your last one. Now what?" Let them run `one-egg-five`: halving says 3, and the answer is 5.
- **Keeping the egg after a break.** The floors below must be settled with one egg fewer. `one-egg-five` catches this too.
- **Asking for more floors than there are.** The count may land exactly on the height of the tower, and that is enough. Let them run `two-eggs-exact`, where a strict comparison gives 6 instead of 5.
- **Updating the counts from one egg up.** The next count then reads a number this drop has already changed. Let them run `two-eggs-small`, which gives 1 instead of 2.

## Prerequisites

- Filling a table from smaller answers.
- Binary search for the smallest value that passes a test.
- The number of ways to choose `i` items from `m`.
