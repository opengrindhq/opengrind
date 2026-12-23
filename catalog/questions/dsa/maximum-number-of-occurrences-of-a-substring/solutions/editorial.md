## Check every allowed length

A piece can start anywhere and have any allowed length, so there are many pieces to compare. We don't know which length wins.

The simplest way is to try them all. Take one length and slide a window of that size along the string. Skip any window with more than `max_letters` different letters. Count the rest in a hash map, a table from each piece to its count. Then do the same for the next length.

The picture below runs this on `s = "cabababa"`, with at most 2 different letters and lengths 3 to 5. Each step is one length, and fills one row of the grid. Watch the best count: the first row finds it, and the longer rows never beat it.

<figure data-figure="every-size"></figure>

This is correct, because every allowed piece is counted. But each length costs a full pass over the string, and each window is read letter by letter. With `k = max_size - min_size + 1` lengths, that is O(n × k × max_size) time. The table holds up to `n` pieces of up to `max_size` letters, so it takes O(n × max_size) space.

## Check only the shortest length

The longer rows found nothing better, and that was no accident. Take a longer piece, such as `abab`, and look at its first three letters, `aba`. The picture below marks every copy of each.

<figure data-figure="first-letters"></figure>

Every copy of `abab` has a copy of `aba` inside it, at the same start. So `aba` appears at least as often. Here it appears once more, at the end, where `abab` has no room.

The short piece is also allowed whenever the long one is. Its letters are some of the long piece's letters, so it can't have more different ones.

So only pieces of length `min_size` need counting. This is a fixed-size sliding window with a hash map of counts. In the picture below, each step counts one short piece. The longer pieces under it begin with that piece, so they are crossed out without being built.

<figure data-figure="shortest-size"></figure>

### Why nothing is missed

Suppose a longer piece had the best count. Its first `min_size` letters are allowed too, and appear at least as often. So the pass over the shortest length already finds a count that high. `max_size` is never needed.

Three slips give a wrong count:

- **Checking `max_size` instead.** On `ababab` with lengths 1 to 3, the longest pieces reach only 2. The single letter `a` reaches 3.
- **Refusing a piece exactly at the limit.** On `abcabc` with 2 letters allowed and length 2, every piece has 2 different letters. A strict less-than returns 0, but the answer is 2.
- **Skipping overlapping copies.** In `bbbbb`, the piece `bb` starts at four places, so its count is 4.

### Cost

There are at most `n` windows. Copying, hashing and checking each one reads its `min_size` letters, so this is O(n × min_size) time. The table can hold a different piece for every window, so it takes O(n × min_size) space.
