## Try every solve-or-skip choice

Solving a question earns its points now, but it may block a better question later. So no question is safe to judge by its points alone. In `[[5, 3], [1, 1], [20, 1]]`, the 5 beats the 1 beside it. But solving it blocks the 20.

The simplest way is to try both choices at every question. Skip question `i`, and the next one to decide is `i + 1`. Solve it, and the next one still open is `i + brainpower + 1`. Work out the best total for each choice, and keep the larger. Past the end of the exam, the total is 0.

Step through the picture, which tries both choices on the first example. Each box is a question reached, and its number after the arrow is the most points from there to the end. Watch for boxes that share a tint.

<figure data-figure="choices"></figure>

This is correct, because every plan is a series of these choices and none is left out. But question 4 is worked out five times in an exam of only five questions. Each extra question can almost double the work. That is O(2^n) time, hopeless for 100,000 questions. The space is O(n), for calls waiting on each other.

## Best score from each position onward, computed backwards

Every box for question 4 gave the same answer. Once we reach a question, the choices before it no longer matter. Only the questions still ahead do. So each question needs one number: the most points from it to the end.

Call that number `best[i]`. It needs only answers further right:

- Skip question `i`, and the total is `best[i + 1]`.
- Solve it, and the total is `points + best[i + brainpower + 1]`.

So we fill the boxes from the last question back to the first. Storing each answer once and building on it is called dynamic programming.

Step through the picture. Purple is the question being decided, and crosses mark what solving it would block. Watch the two arrows: each brings in one total, and the blue box is where the larger one came from.

<figure data-figure="fill"></figure>

The answer is `best[0]`, which covers the whole exam.

### Why nothing is missed

A plan from question `i` starts with a skip or a solve. There is no third choice. After either one, the best way to finish is already in a box, because both boxes lie to the right. So the larger total is the best possible.

### Two easy slips

Solving jumps to `i + brainpower + 1`, not `i + brainpower`. Without the `+ 1`, the last blocked question gets solved too. On `[[5, 1], [5, 1], [5, 1], [5, 1]]` that returns 20, but the answer is 10.

A jump can also go past the end, as question 3 does in the picture. Cap it at `n`, where the extra box holds 0.

### Cost

Each question takes two lookups and one comparison, so this is O(n) time. The boxes take O(n) space. A brainpower can be large, so a solve may look up a box far to the right, and we keep them all.

The total can reach 5 billion, from 50,000 solved questions worth 100,000 each. In C++ and Java, use a 64-bit integer.
