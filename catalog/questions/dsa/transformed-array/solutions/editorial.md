## Walk each move one step at a time

Every position has its own move to make, and some moves leave the array. A step past the last position arrives at position 0. A step left from position 0 arrives at the last position.

So do what the statement says. For each position, start there and take its steps one by one. When the steps run out, copy the value you are standing on.

The picture below walks the first example. Watch the pointer on the last walk, which goes past the end.

<figure data-figure="walk"></figure>

Each walk reads `nums`, and each answer goes into a separate `result`. If we wrote answers into `nums`, a later walk could copy an answer instead of a given value.

This is correct, but a value of 100 costs 100 steps, even in an array of two positions. With `m` as the size of the largest move, it takes O(n × m) time. The result takes O(n) space.

## Land by remainder

Most of a long walk is wasted. In an array of 5, moving 7 steps right goes once around and then 2 steps more. A whole lap brings you back to where you were, so it changes nothing.

So skip the walk and do one sum. Starting at `i`, the move ends at `i + nums[i]`, if we count on as though the array never ended. We call that number `reach`. Then add or take off whole laps until it is a real position.

The picture below does this on the fourth example. The grid writes the count out lap after lap. Watch the orange number: whichever row it is in, its column is the landing position.

<figure data-figure="laps"></figure>

What is left after taking off whole laps of `n` is the remainder when dividing by `n`. So the landing position is `reach % n`.

### Why it's correct

Each step right adds 1 to the count, and each step left takes 1 away. So `reach` counts every step of the walk. Two numbers that differ by whole laps are the same place on the circle. Only one of them lies from 0 to `n - 1`, and the remainder finds it.

A zero needs no special case. It lands on its own position, which holds 0.

### The negative remainder

Python gives `-1 % 5` as 4, which is what we want. C++, Java and JavaScript give -1, which is not a position. There, add `n` and take the remainder again: `(reach % n + n) % n`.

Adding `n` once to `reach`, with no remainder first, is not enough. In `[-100, 100, -100]`, position 0 reaches -100. One lap more is -97, still outside the array.

### Cost

Each position takes one sum and one lookup, however long its move is. That is O(n) time. The result takes O(n) space.
