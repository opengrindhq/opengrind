## Rescan the row each step

A step counts when the first `i` bits are on and nothing after them is. The bits light up in a mixed order, so the row can look nearly right and still have a gap.

The simplest way is to keep the row and read it after every step. After step `i`, read bits 1 to `i`. If one is off, the row isn't lined up. If they are all on, it is.

We don't need to read past bit `i`. Only `i` bits have been lit so far. If they are the first `i`, none is left to be on further right.

The picture below does this on the fourth example. Each row of the grid is the row of bits after one step. Watch how often the blue and green cells cover the same columns.

<figure data-figure="rescan"></figure>

It is correct, but it reads the same bits again and again. When every step lines up, step `i` reads `i` bits. With 50,000 bits that is over a billion reads. The time is O(n²), and the row takes O(n) space.

## Track the largest position switched on

After step `i` we already know how many bits are on: exactly `i`. The only question is whether they have a gap. The picture below shows the same row after two steps and after three.

<figure data-figure="no-room"></figure>

So one number tells us: the highest position that is on.

- **It equals `i`.** There are `i` different bits on and none is past `i`. They can only be bits 1 to `i`.
- **It is larger than `i`.** That bit is on too far right, so the row isn't lined up.

It can't be smaller, because `i` different positions must reach at least `i`.

A new bit can only raise the highest position. So keep it as we go, which is called a running maximum. After each step, count the step if the highest position equals the step number.

The picture below runs this on the same example. The orange bit is the highest one on. While it sits outside the brace, the row isn't lined up.

<figure data-figure="walk"></figure>

The code never reads the row, so it doesn't need to store it.

### Where it goes wrong

**Checking only the new bit.** It is tempting to count a step when the bit it lights is in its own place, `flips[i - 1] == i`. The picture below runs that code. It makes both kinds of mistake.

<figure data-figure="own-place"></figure>

At step 2 it counts a row with a gap. At steps 3 and 6 it misses a row that is lined up. The smallest case it gets wrong is `flips = [2, 1]`. The row is lined up after step 2, but the code returns 0.

**Comparing before taking the new bit.** On `flips = [1, 2, 3, 4, 5, 6]` the highest position is then always one behind the step. The code returns 0, and the answer is 6. Update the highest position first.

### Cost

Each step does one comparison to update the highest position and one to check it. That is O(n) time. The code keeps only the highest position and the count, so the space is O(1).
