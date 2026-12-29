## Try every cut

Checking one piece is easy. The hard part is choosing where to cut, because a good-looking first piece can leave a rest that can't be cut at all.

The tempting shortcut is to take the longest beautiful piece every time. On `11001110001` that takes `11001`, which is 25. Then it takes `1` and `1`, and it is stuck with `0001`. But taking only `1` first leaves `1001110001`, which is 625, so two pieces are enough.

Taking the shortest piece is no safer. On `101`, it takes `1` and is left with `01`, which can't be cut.

So don't guess. Try every beautiful piece that could come first, and solve the rest the same way. Then keep the smallest count.

The picture below does this on `11111011`. Each box is the position where the rest starts. The number after its arrow is the fewest pieces for that rest, and ∞ means no cut works. Watch the two orange boxes.

<figure data-figure="tries"></figure>

This is correct, because every cut has some first piece, and all of them are tried. But nothing is remembered. Both orange boxes ask about position 7, and the second is worked out from scratch.

The string `1111101` can be cut in two ways: whole, or as `1`, `1`, `1`, `1`, `101`. Repeat it, and the number of cuts doubles with each copy. So the time grows exponentially with the length `n`. A safe upper limit is O(2ⁿ · n²), where checking the pieces from one start gives the n². Space is O(n) for the calls in progress. With 15 digits this still finishes quickly, but a much longer string would not.

## Fewest pieces for each prefix

The fewest pieces for one part of the string don't depend on how we cut the other part. So each part needs only one saved number.

A prefix is the first few digits of the string. Let `best[i]` be the fewest beautiful pieces that cover the first `i` digits. Now look at the last piece of a prefix that ends at `end`. If that piece begins after the first `start` digits, the digits before it are a shorter prefix. We already know its answer, so this way takes `best[start] + 1` pieces.

Try every `start`, skip the pieces that aren't beautiful, and keep the smallest count. No digits need no pieces, so `best[0]` is 0.

Step through the picture on the same string. The blue box is the shorter prefix, and the purple box is the one being filled. Watch box 7, where two last pieces compete.

<figure data-figure="boxes"></figure>

Saving one answer for each prefix, and building longer ones from shorter ones, is called dynamic programming.

### Why nothing is missed

Every cut of a prefix has a last piece, and we try every place it could start. Each box we read belongs to a shorter prefix, so it is already final.

### Two traps

A prefix that can't be cut needs a marker that never looks like a count. The code uses a number larger than any count, shown as ∞ in the picture, and skips it when reading. If the marker is -1 and we add one to it, it becomes 0 pieces. Then `11111011` returns 1, but the answer is 2.

The other trap is the leading zero. The piece `00011001` has the value 25, but it starts with `0`, so it isn't beautiful. The answer for that string is -1. Check the first digit before the value.

### Cost

There are about `n²/2` pairs of a start and an end. Each copies and checks a piece of up to `n` digits. That is O(n³) time, and only 120 pieces for 15 digits. The boxes take O(n) space.
