## Search every position and speed

`A`s alone reach only a few places: 1, 3, 7, 15 and so on. Any other target needs a reverse, and it isn't clear where. The nearest turning point is not always the best one.

So try everything, shortest programs first. What the car can do next depends only on its position and its speed. Call that pair a state. From each state, try `A` and try `R`.

Step through the picture, which looks for position 2. Each cell is a state, and its number is the fewest instructions that reach it. The orange state is taken from the front of a queue, a waiting line. New states join the back. Blue states are one instruction further than the orange one.

<figure data-figure="states"></figure>

States are taken in order of their numbers. So the first one at the target gives the shortest program. This is breadth-first search.

Keep the speed in the state. The car can be at one position with several speeds, and each leads somewhere else. The search also needs a limit on both, or it could drive away forever. Leave room beyond the target, because a best program may pass it. For 12, `AAAARAA` goes out to 15 and comes back.

Up to a target of `T` there are O(T) positions, and O(log T) speeds, since speeds are powers of two. That is O(T log T) time and space. It has the right answer, but for a target of 10,000 it stores about 400,000 states.

## Best program for every distance

An `R` always leaves the car at speed 1 or -1, whatever it was before. So after `R` the past no longer matters, only the distance left. That is the same question again, with a smaller distance.

Now take a distance `i`. Let `k` be the fewest `A`s in a row that reach `i` or pass it. They stop at `2^k - 1`. If that is `i`, the answer is `k`. If not, there are two kinds of plan:

- **Overshoot.** Use `k` `A`s, then `R`. Drive back the rest, `2^k - 1 - i`. The road is the same both ways, so the answer for that distance still holds.
- **Stop short.** Use `k - 1` `A`s, then `R`. Back up with `j` `A`s, which may be none, then `R` again. The car faces forward with the rest to go.

Every rest is shorter than `i`. So fill a box for each distance, shortest first, and each rest is already solved. This is dynamic programming.

Step through the picture, which goes up to distance 5. The blue stretch of road is the rest, and the blue box holds its answer. The arrow between the boxes adds the instructions used before the rest began. Watch distance 5, where the last way wins.

<figure data-figure="distances"></figure>

That winner is `AARARAA`, with 7 instructions. The car stops at 3, backs up one, then drives 3 more. Turning at 7, or turning twice at 3, takes 8.

### Why these plans are enough

A program is a list of runs: forward, back, forward, and so on. The order of the forward runs doesn't change where the car ends, or the count. The same is true of the backward runs. So we may put the longest forward run first.

With more than `k` `A`s, the drive back would be longer than the target itself. With fewer than `k - 1`, each run covers less than half the distance. Then it takes at least three forward runs, and every extra one costs two more `R`s.

After stopping short, the first run back has at most `k - 2` `A`s. With `k - 1` the car would be back at its start.

This is an outline, not a full proof. The two approaches do agree on every target up to 2,000.

### The trap

Trying only the overshoot gives 8 for distance 5. Turning twice at 3 without backing up gives 8 too. On distance 9, that second mistake returns 9, but the answer is 8.

Count both `R`s when stopping short: `(k - 1) + 1 + j + 1`. Dropping one returns 4 for distance 4, where the answer is 5.

### Cost

For a target `T`, there are `T` distances. Each tries at most about log T plans, and each plan reads one box. That is O(T log T) time. The boxes take O(T) space.
