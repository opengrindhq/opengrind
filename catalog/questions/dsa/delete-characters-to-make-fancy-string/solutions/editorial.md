## Delete one letter at a time

Two equal letters side by side may stay. So when you read a letter, you can't tell from that letter alone whether it has to go.

The simplest way is to search for the problem. Look at three letters side by side, starting from the left. If they are all equal, delete one of them, then search again from the first letter. Stop when a whole search finds nothing.

The picture below does this on `abbbcc`. Watch the grid under it. The second search fills the same columns again.

<figure data-figure="one-at-a-time"></figure>

It is correct. It deletes only from a run that is too long, and it stops only when no such run is left. A run is a stretch of equal letters side by side.

But it repeats a lot of work. Take 100,000 letters made of `qqqw` again and again. Each of the 25,000 blocks needs a deletion, and each deletion sends us back to the start. That is about 940 million looks. In general it takes O(n²) time, and O(n) space for the new string made at each deletion.

## Copy across with a run check

After a deletion, the letters we already passed are still fine. There is no reason to look at them again.

So read `s` once and build the answer in a new list, `out`. A new letter goes at the end of `out`. It can only make three in a row with the last two letters there. One check decides:

- **Both are equal to the new letter.** Adding it would make three in a row, so skip it.
- **Otherwise,** add it.

The picture below runs this on `abbbcc`. Watch the brace. The third `b` is skipped because both letters under the brace are `b`. The second `c` finds only one `c` there, so it stays.

<figure data-figure="copy-across"></figure>

### Why it deletes the fewest

A run of five can keep at most two letters, whatever we do. So at least three must go. This pass deletes exactly those three, and it never touches a run of one or two.

Two runs never join into one either, because every run keeps at least one letter. So each run can be settled alone. The picture below shows a run of five, in `xxxxxyz`. While letters are skipped, `out` doesn't change, so its last two letters keep blocking the next `x`.

<figure data-figure="long-run"></figure>

### The trap: looking back one letter, or three

Checking only the last letter kept can't tell a pair from three in a row. On `mmnn` it returns `mn`, but nothing should be deleted.

<figure data-figure="one-letter-check"></figure>

Checking the last three is too late. On `ooo` the third `o` is already in `out` before the check can stop it.

<figure data-figure="three-letter-check"></figure>

### Fewer than two letters kept

At the start there are no two letters to check. The code tests the length of `out` first, so the first two letters always go in. On `k`, that is all that runs.

### Cost

Each letter is read once, and its check looks at two letters at most. That is O(n) time. `out` can hold every letter of `s`, so it takes O(n) space.
