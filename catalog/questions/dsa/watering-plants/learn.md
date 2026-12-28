## Pattern

Simulation: follow the rules one plant at a time, and count a whole trip with one sum instead of step by step.

## Key insight

Every plant is reached by one step from the place before it, refill or not. So a refill before plant `i` only adds the road behind it: `i` steps back to the river and `i` steps out again.

## Questions that lead there

1. Show `question`. How far is plant 0 from the river? How far is plant 2?
2. If the can never ran out, how many steps would the walk take?
3. At each plant, what must you know to decide whether to go back?
4. You have just watered plant 1, and the can is too low for plant 2. How many steps is it to plant 2 straight on, and how many by way of the river?
5. Show `detour`. Which step do both ways share?
6. So how many steps does the refill add? What would it add before plant 4?
7. What does the can hold after a refill and one watering?
8. Show `walk`, then step through it. Before each step, compare the top two bars and say whether there will be a trip.
9. What should happen when the two bars are the same length? Show `tie`, then step through it.

## Traps

- **Going back when the can holds exactly enough.** Ask: "Does the can fall short here?" Let them run `exact-fit-trap`: it gives 4, and the answer is 2.
- **Going back only when the can is empty.** One unit left is not enough for a plant that needs 3. Let them run `example-4`: it gives 9, and the answer is 17.
- **Counting the step onto the plant twice.** Adding `i + 1` steps each way counts it again. Let them run `example-1`: it gives 9, and the answer is 7.
- **Walking home at the end.** Ask where the walk stops. Let them run `one-plant`: it gives 2, and the answer is 1.

## Prerequisites

- One pass over an array, using each index.
- Keeping a running total and a running amount left.
