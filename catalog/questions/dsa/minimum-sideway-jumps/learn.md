## Pattern

Dynamic programming over a few states. Keep one number for each lane the frog could be in, and update all three once per point.

## Key insight

Two trips that stand in the same lane at the same point have the same road ahead. Only the one with fewer side jumps matters. So the past shrinks to three numbers, one for each lane.

## Questions that lead there

1. Show `question`. The list says 2 at point 1. What does that mean on the road?
2. Which of the frog's moves cost something?
3. A rock is right ahead. How would you pick the lane to jump to? Show `lowest-lane`, then step through it.
4. The first jump went to lane 1. When did it turn out to be a poor choice?
5. Look at the last step. Both trips end in lane 1. Can the one with more side jumps ever catch up?
6. So at one point of the road, how many numbers do you need to keep?
7. What are those three numbers at point 0, before the frog walks anywhere?
8. Now walk one point forward. What happens to the number of a lane with a rock? And to the others?
9. A lane had a rock one point back and is clear now. How does the frog get into it, and what does that cost? Show `three-counts`, then step through it.
10. The road is over. Which of the three numbers is the answer?

## Traps

- **Jumping to the lowest clear lane.** Ask: "After that jump, how far can the frog walk before it has to jump again?" Let them run `lowest-lane-trap`.
- **Letting a blocked lane keep its old number.** Ask: "Can the frog stand on a rock?" Let them run `one-block`.
- **Finding the smallest number before blocking the lane.** Ask: "Which box does that jump start from?" Let them run `example-2`.
- **Starting all three numbers at zero.** Ask: "The frog starts in the middle. What does it cost to stand in another lane?" Let them run `one-block`.
- **Counting the rocks in lane 2.** Ask: "Does the frog have to go back to lane 2 after each rock?" Let them run `blocked-to-the-end`.

## Prerequisites

- One pass over a list.
- Updating a few running values in the right order.
