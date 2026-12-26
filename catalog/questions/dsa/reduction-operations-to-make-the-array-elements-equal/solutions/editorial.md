## Make the moves one at a time

The array changes after every move, so it is hard to see the count in advance. The plain way is to make the moves and count them.

Each move scans the array for the largest value and its leftmost place. A second scan finds the next value below it. Then that one number is lowered. We are done when all the numbers are equal.

The picture below runs this on the second example, `[4, 9, 4, 6]`. Watch the column under the 9.

<figure data-figure="each-move"></figure>

This is correct, because it does exactly what the statement says. It is slow, because every move scans the whole array again.

There can also be a great many moves. When all `n` numbers are different there are about n² / 2, which is over a billion for 50,000 numbers. Each one costs a scan of `n` numbers, so the time is O(n · moves), up to O(n³). The working copy takes O(n) space.

## Count each number's moves at once

Look at the finished grid by column. The 9 stopped at 6 and then at 4, so it made two moves. The 6 stopped only at 4, so it made one.

**A number stops once at every different value below it, whatever the other numbers do.** Call the count of those values its level. The answer is the sum of all the levels, and no move has to be made.

Sorting makes the levels easy to find. Walk from the smallest number to the largest. When the value changes, the level goes up by one. When it repeats, the level stays the same. Equal numbers stand side by side, so no value is counted twice.

The picture below fills the same grid, one whole column at a time.

<figure data-figure="whole-path"></figure>

Both pictures end with the same three orange cells. The first way paid a scan for each cell. The second adds a whole column in one step.

### Why no stop is missed or added

A move lowers a number to the next value in the array, so it can't jump over one. The value it lands on was there already, so no move makes a new value.

A value also can't disappear while something is above it. Only the largest numbers move, so every lower value is still there when a number comes down to it. That is why the levels can be counted from the starting array.

### Two traps

The first trap is one move for each number above the smallest. A number may have other values in between. The picture below shows this on `[6, 1, 4]`.

<figure data-figure="one-move-each"></figure>

The second trap is counting every smaller number. Equal numbers are one stop, not several. The picture below shows this on `[1, 1, 2]`.

<figure data-figure="repeats-counted"></figure>

Repeats matter in another way: each copy makes its own moves. In `[3, 3, 3, 3, 1, 1, 2]` all four 3s have level 2, and the 2 has level 1. That makes 4 · 2 + 1 = 9 moves. So the level is added for every number, not only when it changes.

One number, or an array of equal numbers, never leaves level 0. The answer is 0.

### Cost

Sorting takes O(n log n) time. The walk after it takes O(n), so the total is O(n log n). The sorted copy takes O(n) space.
