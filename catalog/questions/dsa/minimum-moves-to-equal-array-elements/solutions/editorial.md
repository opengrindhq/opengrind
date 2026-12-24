## Play the moves one at a time

A move changes almost every element, and the value they all meet at keeps rising. So it's hard to see how far there is to go.

Start by playing the moves. We want the elements equal, so leave out a largest one each time and raise the rest. Stop when all are equal.

The picture below plays `nums = [3, 1, 4, 2]`. Each element is a column of blocks, and the orange blocks stand above the smallest element. Watch which block each move takes off.

<figure data-figure="play-moves"></figure>

Every element but one goes up by 1, and the smallest goes up with them. The left-out element doesn't, so it comes one unit closer to the smallest. That is the block that goes. All the other gaps stay as they were.

This gives the fewest moves, for a reason the next part explains. But two elements can start 2 billion apart, which takes 2 billion moves. Each move touches all `n` elements, so the time is O(n · moves). The copy of the array takes O(n) space.

## Measure each element above the smallest

One move takes off one orange block. So we don't need to play the moves. We can count the orange blocks at the start.

For `[3, 1, 4, 2]` the elements stand 2, 0, 3 and 1 above the smallest. These gaps add up to 6, the number of moves we played.

One pass is enough to count them. Take the total of all the elements. Then subtract the level part, which is what the total would be if every element were as low as the smallest:

`moves = sum(nums) - n × min(nums)`

The picture below works this out on the same array. First the columns are added up. Then the level part comes off, and the green blocks left are the moves.

<figure data-figure="take-off-base"></figure>

### Why no other plan is shorter

The elements are equal only when the gaps add up to 0. Leaving out an element above the smallest takes 1 off that sum. Leaving out the smallest doesn't help: the others move further away from it. So no move takes off more than 1, and the count can't be smaller than the sum of the gaps.

Leaving out a largest element takes off exactly 1 every time, until no gap is left. So that count can be reached.

### Where it goes wrong

It's tempting to measure up to the largest element instead. That would fit a move that raises a single element. Here it fails: on `[1, 2, 4]` it gives 5, but 4 moves are enough.

Negative numbers need no special case. In `[-3, 0, 4]` the total is 1 and the level part is 3 × -3 = -9. The answer is 1 - (-9) = 10.

The total can pass 32 bits even though the answer doesn't: 100,000 elements of a billion each add up to 10^14. Keep the total and the level part in 64 bits.

### Cost

One pass finds the total and the smallest element, so the time is O(n). Only a few numbers are kept, so the space is O(1).
