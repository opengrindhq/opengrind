## Memoized walk with a cut-off above k

The staircase never ends, and Alice may keep moving after she reaches stair `k`. So two things are unclear: when to stop following her, and how to count without following every walk one by one.

### When to stop

Two facts help. She can't step down twice in a row, and every jump lifts her at least one stair. So once she is far enough up, she can't get back.

The picture below uses `k = 4`. Go through it and ask which is the highest stair that can still lead to stair 4.

<figure data-figure="too-high"></figure>

Stair `k + 1` can still reach `k` with one step down. Any stair above `k + 1` can't, so it gives 0 ways. This is the cut-off, and it makes the walk finite.

Reaching `k` itself is no reason to stop. She can jump past it and step back down to it.

### Follow every move

Now ask one question at every stair: how many ways reach `k` from here? The answer is a sum of three parts:

- 1 if this stair is `k`, for stopping here
- the ways after a jump up
- the ways after a step down, if she may make one

With only the cut-off, this is right but slow. She can step down or not before each jump, so each extra jump doubles the walks. For `k = 10^9`, that is about 3 billion calls.

### Remember each situation

Many of those walks meet. Down, jump, jump puts Alice on stair 3 with a jump of 4 next. So does jump, down, jump. From then on, the same moves are open to her, so the count must be the same.

Three facts decide what she can do next: her stair, the value of `jump`, and whether her last move was a step down. We work out each such state once and store its count. This is memoization.

The picture below runs the code with `k = 2`. The row shows the two moves from one stair. The tree shows every stair the walk visits, with the number of jumps so far beside it. Each step finishes one box, by adding up the boxes under it. Watch for the two orange boxes. The second has nothing under it, because its count was already stored.

<figure data-figure="walk"></figure>

The answer is 4. Notice the first box for stair 2. It counts 1 for stopping there and 1 more for going on and coming back.

### Why it's correct

Every move Alice may make is followed, and the cut-off drops only stairs that never lead to `k`. Each box counts its own stop and each next move once, so no way is missed or counted twice.

Two mistakes are easy to make. If you stop at the first arrival, `k = 2` gives 3 instead of 4. If you leave the last move out of the stored state, it also gives 3. A box where she may step down then shares its count with one where she may not.

### Cost

After `j` jumps, the jumps have taken her from stair 1 to stair `2^j`, minus one for each step down. There is at most one step down before each jump and one after the last, so at most `j + 1`. Each value of `jump` therefore has only about `j` possible stairs.

The jumps double, so only about log k of them fit below the cut-off. That makes O(log² k) states, each with constant work. Time and space are both O(log² k), taking a memo lookup as one step. For `k = 10^9`, the 3 billion calls shrink to 930 states.
