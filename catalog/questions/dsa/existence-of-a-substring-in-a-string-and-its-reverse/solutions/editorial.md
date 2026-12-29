## Compare every piece with every piece

A shared piece can sit at one place in the string and at a different place in the reversed string. So looking at the same place in both isn't enough. In `cabaed`, the piece `ab` starts at position 1. In the reversed string, `deabac`, it starts at position 2.

The simplest way is to list the two-letter pieces of both strings and compare every piece with every piece. If two are the same, the answer is `true`. If no two are, it is `false`.

The picture below does this for `cabaed`. The grid has a row for each piece of the string and a column for each piece of the reversed string. Each step settles one cell.

<figure data-figure="every-pair"></figure>

It is correct, because no comparison is skipped. But a string of `n` letters has `n - 1` pieces, so the grid has about `n²` cells. When nothing matches, all of them are checked. That is O(n²) time, and O(n) space for the two lists.

With at most 100 letters this passes. The waste is still easy to see: `ca` had to be compared with all five pieces to learn that it isn't there.

## Look each reversed piece up in a set

For one piece of the reversed string, we only need to know whether it is anywhere in `s`. We don't need to know where. A set answers exactly that question: it keeps items, and tells you in one step, on average, whether an item is in it.

So make two passes:

1. Put every two-letter piece of `s` in a set.
2. Read the pieces of the reversed string, and look each one up. The first one found makes the answer `true`.

In the picture below, watch the grid during the second pass. Each lookup that finds nothing crosses out a whole column, where the first approach crossed out one cell at a time.

<figure data-figure="lookup"></figure>

### Why it is correct

The set holds every piece of `s` before the first lookup. So a piece that isn't in the set matches no piece of `s`, and its whole column can go. A piece that is in the set is a shared piece. If every lookup misses, every column is crossed out and the answer is `false`.

### Where it goes wrong

- **Ignoring the order of the letters.** In `wxyz`, the reversed string has `yx` but not `xy`. The answer is `false`. Every piece is in the reversed string turned round, so a check that ignores order says `true` for any string of two letters or more.
- **Asking for a palindrome,** a string that reads the same both ways. `pqrsqp` isn't one, yet `pq` is in both directions. One shared piece is enough.
- **Reading one piece too many.** The last piece starts at the second to last letter. In Python, a slice that starts at the last letter gives one letter and no error. Then the string `a` seems to match itself.

### Cost

Each pass reads `n - 1` pieces, and each piece takes constant work on average. That is O(n) time. The set and the reversed string take O(n) space.

### Without the reversed string

Reading backwards turns each piece round: `ba` in `s` becomes `ab` in the reversed string. So `ab` is a shared piece exactly when `s` holds both `ab` and `ba`. A double letter such as `zz` is its own turned-round piece, so it always counts. This lets you skip the reversed string: take each piece of `s`, turn it round, and look that up in the set.
