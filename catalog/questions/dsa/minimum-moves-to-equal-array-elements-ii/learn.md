## Pattern

One shared target, chosen so the total distance is smallest. Sorting makes the best target easy to spot.

## Key insight

Moving the target one step toward the side with more numbers lowers the total, as long as more numbers lie on that side. The best target has as many numbers above it as below it. Once the numbers are sorted, that value is the one at the middle position.

## Questions that lead there

1. Pick a shared value. What does one number cost to move to it?
2. Try three numbers and a few targets by hand. Which target wins?
3. Move the target one step. When does the total go down, and when does it go up?
4. Where does the target stop helping? What do the numbers on each side look like then?
5. How do you find that spot quickly in a list that is not yet sorted?

## Traps

- **Moving everything to the average.** Ask: "What happens to the average when one number is huge?" Let them run `mean-trap`.
- **Taking the middle of the list as given.** Ask where the middle value sits before sorting. Let them run `unsorted-middle-trap`.
- **Forgetting the sign.** A number below the target still costs moves. Let them run `zero-and-negatives`.
- **Large answers.** Ask how big the total can get with 100,000 numbers spread out. Let them run `big-two-clusters`.

## Prerequisites

- Sorting a list and reading values by position.
- Absolute value and summing distances.
- A simple exchange argument: why moving a target one step can only help or hurt.
