## Two stacks, one per waiting stage

Finding the first larger number to the right is a known job. The second one is harder, because it may be smaller than the first.

The simplest way is to walk right from each number and count the larger ones. At the second, stop and write it down. This is correct, but a list that only falls makes every walk go to the end. For 100,000 numbers that is about 5 billion looks. It takes O(n²) time, which is too slow.

### Why asking twice fails

There is a tempting shortcut. Find each number's next larger number, then take the next larger number of that one. The picture below tries it on the fourth example. Watch the 20.

<figure data-figure="chain"></figure>

The 60 only knows about numbers larger than 60. The 20 needs any second number larger than 20, and 40 will do. So each number has to keep waiting for itself, even after it has met its first larger number.

### Give each wait its own stack

Turn the search round. Don't send each number to look right. Let each new number answer the ones already waiting.

A number waits twice: for its first larger number, then for its second. **So keep two groups. A new number answers everyone smaller than it in the second group, and moves everyone smaller than it from the first group to the second.**

We don't want to check a whole group each time. In both groups, the values never rise from the oldest entry to the newest, so the smallest is always at the end. A new number checks from that end and stops at the first one that isn't smaller. We add and remove only at that end, so each group is a stack. A stack whose values stay in order like this is called a monotonic stack.

The picture below runs both stacks on the fourth example. Watch the 40: it lands on the first stack, moves to the second, then gets its answer.

<figure data-figure="two-stacks"></figure>

### Why the order holds

The first stack is easy. Everyone smaller than the new number has just left it, so the new number lands on one at least as large.

The second stack needs more care. The new number has just answered everyone there who was smaller than it. Whoever is left is at least as large as the new number, and everyone moving over is smaller. So the movers belong on top, in the order they already had.

Three slips break this:

- **Moving them in the order they come off.** That turns them upside down. The larger one then sits on top and hides the smaller one. On `falling-with-bump`, `[9, 8, 7, 1, 8, 2]`, the 1 never gets its answer of 2.
- **Moving before answering.** The new number would then count twice for the same number. On `two-values`, `[2, 9]`, the 2 would get 9. The right answer is -1.
- **Counting an equal number as larger.** On `all-zeros`, `[0, 0, 0, 0]`, the first 0 would get 0. The right answer is -1.

### Cost

The loops inside the main loop look slow. The last picture shows the same run on the grid of every pair, to count the looks.

<figure data-figure="few-looks"></figure>

A number moves at most once and is answered at most once, so its row has at most two successful looks. A new number has at most one failed look for each stack. That makes at most four looks for each number, however long the list is. The whole run is O(n) time.

Each position sits on at most one stack at a time, so the space is O(n).
