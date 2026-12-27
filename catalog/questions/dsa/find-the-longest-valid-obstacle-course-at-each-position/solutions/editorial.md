## Check every earlier obstacle

A course may skip obstacles, so nothing in the row says which ones belong to it. But one thing is fixed: the course for position `i` ends at obstacle `i`.

So look at what can come just before it. That is any earlier obstacle that is no taller. Obstacle `i` can join the longest course ending at any of those. If `best` is the longest of them, the answer for `i` is `best + 1`. With nothing to follow, `best` is 0 and the course is the obstacle alone.

The picture below fills in the lengths from left to right. Watch the green columns: they are the obstacles the purple one can follow.

<figure data-figure="ending-here"></figure>

Every earlier obstacle that could come before `i` is checked, so nothing is missed. But each obstacle looks back at all the others. For 100,000 obstacles that is about 5 billion looks. The time is O(n²) and the space is O(n), for the lengths.

## Keep the smallest last height for each length

A new obstacle doesn't care where a course went. It asks two things: how long is it, and how tall is its last obstacle?

Now take two courses of the same length. The picture below shows two, and then the next obstacle.

<figure data-figure="lower-end"></figure>

The course that ends lower can be followed by everything the other could, and more. So for each length, one number is enough: the lowest height that can end a course that long. The code keeps these in a list called `tails`.

These heights never go down as the length grows. Take the last obstacle off a course of 3 and you have a course of 2 that ends no taller. So `tails` is a staircase.

A new obstacle of height `h` can follow every step no taller than `h`. Those steps all come first, so the last of them is the longest course it can join. Say there are `pos` of them. The answer is `pos + 1`.

Then write `h` just after them. Either it adds a new step, or it lowers the step that was there. Because `tails` is sorted, a binary search finds the place without looking at every step.

The picture below places each obstacle on the staircase. Watch where the purple one lands.

<figure data-figure="staircase"></figure>

Lowering a step pays off later. The second 4 brings the step for length 2 down from 6. That is why the 5 after it can make a course of 3.

### Why it is right

The answer is never too long: a real course of `pos` obstacles ends no taller than `h`, so adding `h` makes a real course of `pos + 1`.

It is never too short. Take the longest course ending at `h`, and remove `h`. What is left ends no taller than `h`, so the step for its length is no taller either. The search passes that step.

The staircase itself need not be one course. After the second 4, it holds 3, 4 and 8, though the 8 stands before that 4. Each step ends a course of its own.

### The trap: equal heights

An obstacle may follow one of the same height. So the search must pass equal steps and stop at the first one that is strictly taller. The picture below stops too early, on `[7, 3, 7, 7]`.

<figure data-figure="equal-trap"></figure>

### Cost

Each obstacle does one binary search over at most `n` steps, so the time is O(n log n). The space is O(n), for `tails` and the answers.
