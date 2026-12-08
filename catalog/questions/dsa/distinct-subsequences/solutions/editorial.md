## One count per prefix of t, updated letter by letter

Keep a list `ways` with one entry for each prefix of t. `ways[j]` is how many ways the first j letters of t can be spelled from the part of s read so far. The empty prefix can always be spelled in one way, so `ways[0]` starts at 1 and the rest start at 0.

Read s one letter at a time. For each letter, go through the prefixes from the longest down to the shortest. If the letter equals t's letter at position j - 1, then every way that spelled the shorter prefix can be extended by this letter. So add `ways[j - 1]` to `ways[j]`.

Going from the longest prefix down is what keeps each letter from being used twice. When `ways[j]` is updated, `ways[j - 1]` still holds the count from before this letter.

Walk through `s = "pipeline"` and `t = "pie"`. The list starts as `[1, 0, 0, 0]`.

- p: only `ways[1]` matches, so `[1, 1, 0, 0]`.
- i: `ways[2]` takes `ways[1]`, so `[1, 1, 1, 0]`.
- p: `ways[1]` takes `ways[0]` again, so `[1, 2, 1, 0]`.
- e: `ways[3]` takes `ways[2]`, so `[1, 2, 1, 1]`.
- l and n: nothing matches.
- i: `ways[2]` takes `ways[1]`, which is 2, so `[1, 2, 3, 1]`.
- e: `ways[3]` takes `ways[2]`, which is 3, so `[1, 2, 3, 4]`.

The answer is the last entry, 4.

Each letter of s touches at most m prefixes, so the time is O(n m), where n and m are the lengths of s and t. The list has m + 1 entries, so the space is O(m).

## Try every choice, letter by letter

Walk through s and t together. At each letter of s, either skip it, or, if it matches the next letter of t, use it. Add up the ways that the two choices give. This is correct, because every way is one path through these choices.

But a single pair of strings can have a huge number of paths. For all-equal letters, the number of paths grows with the number of ways to choose positions, which quickly becomes far too many for strings of length 1000.
