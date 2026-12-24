## Check each edit against the original, then join the pieces

Replacing one piece of text is easy. The hard part is that a replacement can be longer or shorter than what it replaces. Every letter after it then moves, and the positions in the other edits no longer point where they should.

The first idea most people try is to apply the edits one after another. The picture below does that on `s = "pqrstu"`. Watch what the second edit finds at position 4.

<figure data-figure="in-turn"></figure>

The edit asked about position 4 of the original string. This version looked at position 4 of a different one.

It is also slow. Each replacement builds the whole string again, for up to `k` edits.

So split the work in two. First decide which edits count, without changing anything. Then write the answer.

### Check first

As long as `s` stays the same, every position stays true. So compare each source with the letters of `s` at its start position. Keep the edit only if they are all equal.

The picture below checks the three edits of the third example. The second one starts with the right letter, and still fails.

<figure data-figure="check"></figure>

A source can also be longer than what is left of `s`. That is a miss too, and the comparison must not read past the end.

### Then join the pieces

The kept edits never overlap, so along `s` they come one after another, with untouched text between them. Sort them by start position. Then the answer can be written from left to right.

Keep `pos`, the position in `s` to go on from. It starts at 0. For each kept edit, do three things:

1. Copy the letters from `pos` up to the edit's start.
2. Write the edit's target.
3. Move `pos` just past the source.

After the last edit, copy the rest of `s`. In the third example, the edits were kept as 5 then 1. Sorted, they are 1 then 5.

<figure data-figure="join"></figure>

The dropped edit at position 3 leaves no trace. Its letters are copied like any others.

### Why it's correct

Each check reads the original `s`, as the question asks, so the order of the checks can't matter. In the second part, `pos` only moves right, and each letter of `s` is either copied or replaced, exactly once. New text goes into the answer and never into `s`, so its length can't move anything.

One slip is to move `pos` by the length of the target. On `s = "abcabc"` with both `abc` replaced, by `x` and by `yy`, that copies letters which were already replaced. Skip the source's length, because `pos` counts letters of `s`.

### Cost

Let `n` be the length of `s`. Each check compares at most the length of its source, so the checks cost the total length of the sources. Sorting costs O(k log k). Writing the answer costs `n` plus the total length of the targets. The time is the sum of these.

The pieces hold the answer, so the space is O(n + total target length).
