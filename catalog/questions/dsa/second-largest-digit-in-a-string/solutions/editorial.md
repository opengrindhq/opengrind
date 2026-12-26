## Read once, remembering the best so far

Finding the largest digit is easy. The second largest is harder, because the largest may appear again and look like a second one.

### The first idea: put the digits in order

Leave out the letters, sort the digits from largest to smallest, and read the second place. The picture below does this on `x9y7z9`, and shows what a repeat does.

<figure data-figure="each-once"></figure>

So each digit must be kept only once before we read the second place. If fewer than two different digits are left, the answer is -1.

Sorting every digit costs O(n log n) time for a string of length `n`, and the list takes O(n) space. We can drop repeats before we sort. Then at most ten digits are left, so the time is O(n) and the space is O(1). That is fast enough. But it still builds and sorts a list, and we read only one place in it.

### The insight: two digits are enough

Once two larger different digits have been read, a digit can never be the second largest. So one pass needs to remember only two:

- `largest`, the largest digit read so far.
- `second`, the largest digit read so far that is below `largest`.

Both start at -1, which means none yet. Letters are skipped. Each digit `d` then does one of three things:

- **It is above `largest`.** The old `largest` moves down to `second`, and `d` becomes `largest`.
- **It is below `largest` and above `second`.** It becomes `second`.
- **Anything else.** It equals `largest`, or it is no larger than `second`. Nothing changes.

The picture below runs this on `3x9y7`. A pale box is the third case: a digit landing there changes nothing. Watch the pale boxes spread as the markers move up.

<figure data-figure="hold-two"></figure>

### Why nothing is missed

After each character, `largest` and `second` are right for the part read so far. When a digit beats `largest`, every digit before it was at most the old `largest`. So the old `largest` is the best one below the new digit, and no search is needed. When a digit falls between the two, it beats every other digit below `largest`. At the end, the two are right for the whole string.

### When there is no second digit

On `33`, nothing is ever below the largest. The picture below shows why no extra check is needed.

<figure data-figure="only-repeats"></figure>

A string with no digits, such as `hello`, also ends with `second` at -1.

### The traps

- **Counting a repeat.** Code that tests `d >= largest` moves 3 down to `second` on `33`. It returns 3, but the answer is -1.
- **Trusting the reading order.** In `3x9y7`, the second digit you read is 9. That is the largest, not the second largest.
- **Starting both at 0.** On `5`, the 0 moves down to `second`, and that code returns 0. But no 0 was read, so the answer is -1. On `90` the answer really is 0, so the two cases must look different.

### Cost

Each character takes a few comparisons, so the time is O(n). Two numbers take O(1) space. Dropping repeats and then sorting has the same bounds. What we save is the list and the sort.
