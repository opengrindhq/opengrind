## Scan forward from every possible start

The letters of `s2` must appear in order, but other letters may sit between them. So one start can match `s2` in several ways, and many starts can match it. We need the shortest piece among them all.

Begin with one start. The best piece begins with the first letter of `s2`, or we could cut that letter off and get a shorter piece. From there, read to the right. Take each letter of `s2` at the first place it appears.

Taking the first one is safe. Whatever comes after a later copy also comes after the first copy, so waiting can only push the end further out. This is a greedy scan, and it finds the shortest piece from that start.

Do this for every start and keep the shortest piece. The picture below runs it on `s1 = "babxcabcc"` and `s2 = "abc"`. Watch the second start beat the first.

<figure data-figure="every-start"></figure>

So we can't stop at the first match. On this example that would return `abxc`, but the answer is `abc`.

Starts are tried from left to right. We replace the best piece only when a new one is strictly shorter, so a tie keeps the leftmost.

Each start may read to the end of `s1`. For `n` letters in `s1`, that is O(n²) time and O(1) extra space. Take 20,000 letters `a`, and an `s2` that ends in a `b` that never comes. That is about 200 million reads, which is too slow.

## Table of latest starts

The scan reads the same letters again for each start. Look at it from the other side: fix where the piece ends, and ask where it should start.

**Of all the matches that end at one place, the latest start gives the shortest piece.** So we never need the earlier starts.

Keep one number for each beginning (prefix) of `s2`: the latest position where a match of it can start. For `abc`, the prefixes are `a`, `ab` and `abc`. Then read `s1` once:

- The first letter of `s2` starts a new match at its own position.
- Any other letter of `s2` makes a match one letter longer. The start doesn't move, so copy it from the prefix that is one letter shorter.
- A letter that isn't in `s2` changes nothing.

When all of `s2` is matched, the piece runs from the stored start to the letter just read. The picture below shows one row for each letter read. Watch 5 replace 1, one column at a time.

<figure data-figure="latest-starts"></figure>

Building each answer from smaller stored answers like this is called dynamic programming. The picture keeps every row, but the code needs only one row and overwrites it.

### Why nothing is missed

The shortest piece ends at some letter. When we read that letter, the table holds the latest start for that end, so we measure that piece. Forgetting an earlier start is safe too. Whatever letters come next, both matches would finish at the same place, and the later start is shorter.

### The trap: update the longest prefix first

One letter can end several prefixes. With `s1 = "aaaa"` and `s2 = "aa"`, each `a` ends both `a` and `aa`. If `a` is updated first, `aa` copies the new start and uses the same letter twice. The code would return `a`, but the answer is `aa`. Going from the longest prefix to the shortest, each copy reads a start from before this letter.

### Cost

For each of the `n` letters of `s1` we check the `m` prefixes of `s2`. That is O(n × m) time, at most 2 million checks here. The row has `m + 1` numbers, so it is O(m) space.
