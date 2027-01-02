## Leave the last tile or end a carpet on it

Covering the first white tile you see feels natural. It can waste a carpet.

Take the last example, `111011`, with two carpets of two tiles. Starting each carpet on the first white tile still showing covers tiles 0 and 1, then tiles 2 and 3. Tile 3 was already black, and tiles 4 and 5 stay visible. Leaving tile 2 bare is better: only one white tile shows.

So we can't be sure early which white tiles to give up. Instead, look only at the last tile of the floor. It has two cases:

- **No carpet lies on it.** If it is white, it shows. The tiles before it are a floor one tile shorter.
- **A carpet lies on it.** The carpet can't go past the end, so it ends on this tile. The tiles before the carpet are a shorter floor, with one carpet fewer.

Solve both shorter floors the same way and keep the smaller count. Stop when the carpets left are long enough to cover every tile left. Stop too when no carpets are left, and count the white tiles.

Step through the picture. Each box is a shorter floor, and its two lines are the two choices. Watch for the orange boxes.

<figure data-figure="both-choices"></figure>

This is correct, because every box that isn't blue or grey tries both choices. But the orange question, three tiles with one carpet, is worked out twice. On a longer floor such repeats pile up, and each tile can double the work. That is O(2^n) time, and O(n) space for calls up to `n` deep.

## Place the carpets one at a time

The answer for the first `i` tiles depends only on `i` and how many carpets they may use. So there are few different questions, and each needs solving only once.

Keep a row of boxes. Box `i` holds the fewest white tiles showing among the first `i` tiles. With no carpet, it is a running count of white tiles.

Then allow one more carpet and fill a new row, from left to right. Each box compares the same two choices:

- **Leave the last tile bare:** the box on the left, plus 1 if this tile is white.
- **End a carpet on it:** the box in the row above, `carpet_len` columns back.

Step through the picture. Blue is the first choice and orange is the second. The orange tiles in the floor are the ones the new carpet covers.

<figure data-figure="carpet-by-carpet"></figure>

Saving the answers to smaller questions and building larger ones from them is called dynamic programming.

### Why nothing is missed

In the best placement, the last tile is either bare or under a carpet. We compare both, and each reads a box that is already the best for its part.

What if the carpet would stick out past the first tile? Then slide it right until it fits. It still covers every tile up to `i`, so nothing shows, and the code reads box 0. The slid carpet may overlap another, which is allowed. On `111` with two carpets of two tiles, refusing this carpet gives 1, but the answer is 0.

Always read the carpet choice from the old row. Overwriting one row in place would let a single round lay many carpets. On `1001` with one carpet of two tiles, that mistake returns 0 instead of 1.

### Cost

There is one box for each tile and each carpet, and each takes constant work. So time is O(n × num_carpets), at most a million boxes. Only the old row and the new one are kept, so space is O(n).
