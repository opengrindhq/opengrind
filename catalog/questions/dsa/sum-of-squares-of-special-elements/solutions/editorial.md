## One remainder per position

A value counts because of where it sits, not because of what it is. So the work is to find the special positions. The list is also stored from index 0, while positions start at 1.

The plainest check copies the meaning of "divides". To check a position, cut the list into groups of that size, box by box, and see if the last group is full. The picture below does this for the third example, `[4, 4, 4, 4, 4, 4]`. Every value is the same there, yet only some count. Watch the end of each row.

<figure data-figure="groups"></figure>

This is correct but slow. Each of the `n` positions walks along all `n` boxes, which is O(n²) steps, or 2,500 for a list of 50.

### Skip the cutting

We only need to know how many boxes are left over. That number is the remainder of the length divided by the position, and one division gives it: `n % position`. If it is 0, the position is special. So each position costs one step in place of `n`.

The picture below runs this on `[2, 8, 6, 1]`. The value at a position is `nums[position - 1]`. Watch the total stay the same when the remainder is not 0.

<figure data-figure="one-remainder"></figure>

### Why it's correct

A remainder of 0 is exactly what "divides evenly" means, so the check never picks a wrong position. The loop reaches every position from 1 to `n`, so it never misses one. Each special position is checked once, so its square is added once.

Two slips are easy to make:

- Using the position as the index. That reads the value one place too far along, and at the last position it runs off the end of the list.
- Stopping before the length. The length always divides itself, so the last value always counts. On `[9]` the only position is 1, which is also the length, and the answer is 81.

### Fewer divisions, and a trap

Special positions come in partners: two positions that multiply to the length. In each pair, one is at most the square root of `n`. So it is enough to try positions up to the square root and take each partner too. The picture below runs a version of this that forgets one case.

<figure data-figure="counted-twice"></figure>

When the length is a perfect square, its square root is its own partner. Its value must be added once. With that check added, the idea is correct and takes O(√n) time. For 50 values it tries 7 positions in place of 50. That saving is tiny at this size, so the simple loop is the better choice here.

### Cost

Each position takes one division and at most one addition, so the time is O(n). We keep only a total and a few single numbers, so the extra space is O(1).
