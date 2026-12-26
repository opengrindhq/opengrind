## Try every start

A stretch is easy to follow once you know where it begins: walk right until a rule breaks. The hard part is that we don't know where the longest one begins.

So try every start. If the number there is odd, or over the cap, no stretch can begin on it. Otherwise walk right. Stop at a number over the cap, or at two neighbours that are both even or both odd. Keep the length of the longest walk.

The picture below does this on `[4, 7, 6, 9, 2]` with a cap of 8. Look at the walk from the 6: the first walk had already read it.

<figure data-figure="every-start"></figure>

It is correct, because the longest stretch begins somewhere, and we try every position. But a long stretch is walked again from each even number inside it. For n numbers that can reach about n²/4 reads, so the time is O(n²). The space is O(1).

## Extend or restart in one pass

A walk that starts inside a stretch misses the numbers before it. So it is always shorter than the walk from the stretch's first number, and we can skip it.

That leaves one count to keep. `run` is the length of the stretch that ends at the number just read, or 0 if there is none. Each new number changes it in one of four ways:

- **Over the cap:** no stretch can hold it, so `run` is 0.
- **The stretch grows:** `run` is above 0, and this number and the one before it are one even, one odd. Add 1.
- **Even, but it can't join:** a new stretch begins on it, so `run` is 1.
- **Odd, and it can't join:** no stretch can begin on it, so `run` is 0.

`best` keeps the largest `run` so far. Reading the list once like this is called a single pass. It is also a sliding window, whose width is `run`.

Watch the `run` row below. Each count comes only from the one before it.

<figure data-figure="one-pass"></figure>

The third case is the easy one to miss. Here two even numbers meet, and the second one both ends a stretch and begins the next.

<figure data-figure="restart"></figure>

### Why nothing is missed

Every stretch ends at some number. When we read that number, `run` holds the longest stretch ending there, and we compare it with `best` right away. A break changes `run`, never `best`, so an early long stretch is not forgotten.

### The traps

**Dropping to 0 when two even numbers meet.** The second one can begin a new stretch. On `[2, 4, 5]` with a cap of 5, this version returns 1, and the answer is 2.

<figure data-figure="never-restarts"></figure>

**Checking the cap only on the first number.** Every number in the stretch must be within the cap. On `[2, 3, 50, 4, 5]` with a cap of 5, this version counts the 50.

<figure data-figure="cap-once"></figure>

**Leaving out numbers equal to the cap.** The rule is at most the cap. On `[6, 7, 8]` with a cap of 8, the answer is 3, not 2.

### Cost

Each number is read once and compared with the cap and the number before it. So the time is O(n). We keep two counts, so the space is O(1).
