## Measure each run when it ends

A run of one letter is easy to see. The hard part is knowing when it is over, and not losing the one at the end of the string.

The simplest way is to stand on each position and count how many equal letters follow. But a long run is then read again from each of its letters. For 1,000 equal letters that is about 500,000 reads, or O(n²) time. It also finds pieces of a run: in `baaaab`, a count from position 2 gives `[2, 4]`, which is only part of `[1, 4]`.

A run can't end while the same letter keeps coming, and it ends for certain when a different letter comes. So we only have to remember where the current run started, and measure it once, when it ends.

Keep that position in `start`, and move `i` along the string. While `s[i]` equals `s[start]`, the run goes on. When it differs, the run covers `start` to `i - 1`:

- Its length is `i - start`, with no extra one, because `i` is already past the run.
- If the length is 3 or more, write `[start, i - 1]`.
- Either way, the next run starts at `i`.

The last run has no different letter after it. So `i` goes one position past the last letter, and the end of the string ends the run too.

The picture below walks `cccabbb`, the fourth example. Watch for the brace: a run gets its length only at the step that ends it.

<figure data-figure="walk"></figure>

This way of reading a string is often called two pointers: one marks where the run starts, and the other moves ahead.

### Why it is correct

Each run is measured only when the next letter differs or the string is over, so it can't be extended to the right. It started just after the run before it, so it can't be extended to the left. The runs cover every letter once, so none is missed. We meet them from left to right, so the answer is already in order.

### The trap: losing the last run

It is natural to stop the loop at the last letter. The version below does that, on the same string. Watch the last step.

<figure data-figure="last-run-lost"></figure>

You can also measure the last run after the loop. That works, but it repeats the length check, and two copies are easy to get out of step.

The other slip is writing `> 3` where the rule says 3 or more. On `abcccde` that returns an empty list, but the answer is `[[2, 4]]`.

### Cost

The loop takes `n + 1` steps, and each does a fixed amount of work. That is O(n) time. Besides the answer, we keep only a few numbers, so it takes O(1) extra space.
