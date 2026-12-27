## Two-row distance for each word

Picking the closest word is easy once we have each distance. The hard part is the distance itself, because one edit can shift every letter after it. `sea` and `eat` differ at every place, yet two edits are enough: delete the `s`, then insert a `t`.

The simplest way is to try edits blindly until the query becomes the word. But about 180 different words are one edit away from `sea`, and each of those has its own 180 or so. A pair of words 20 edits apart is far out of reach.

### Look only at the last letters

Whatever edits we choose, the two words must end up with the same last letter. Call the last letters `x`, in the query, and `y`, in the word. If they already match, keep them for free. If not, one edit must fix the end:

- **Delete** `x`, and the query gets shorter.
- **Insert** `y`, and that letter of the word is done.
- **Replace** `x` with `y`, and both are done.

Each choice leaves the same question on shorter starts of the two words. There are few different starts, so we answer each pair of starts once and write it down.

The picture below does this for `sea` and `eat`. Each cell holds the distance between two starts. The top row begins with nothing, so it inserts each letter: 0, 1, 2, 3. The left column deletes each letter.

Watch the blue cells, which are the cheapest ways in. The grey ones are read too, but cost more. Where the letters match, the cell turns green and copies its corner. The last cell also turns green: it is the distance between the whole words.

<figure data-figure="distance"></figure>

Solving small questions once and building on them is called dynamic programming. This count of edits is the Levenshtein distance.

### Why each cell is right

When the letters differ, the end must be fixed by a delete, an insert or a replace, and we weigh all three. When they match, keeping them never loses. Neighbouring cells differ by at most one, so a side cell plus one edit can't beat the free corner.

A crossed-out row is never read again. Each cell needs only its own row and the row above. So the code keeps two rows, `prev` and `cur`, and drops the rest.

### Keep the closest word

Now measure every candidate and remember the best. A smaller distance takes over. On an equal distance, the word that comes first alphabetically takes over.

The picture below walks the first example. Watch `fable` arrive second and still win.

<figure data-figure="closest"></figure>

One pass is enough. The best word is always the right answer for the words measured so far.

### The traps

Keeping the first word found at the smallest distance ignores the tie rule. For `dat` with `cat` then `bat`, it returns `cat`, but the answer is `bat`.

Filling the top row with zeros makes inserted letters free. With an empty query and `bb`, `aaa` and `c`, every distance becomes 0. Then `aaa` wins, but the answer is `c`.

### The cost

Take `n` words, a query of `m` letters, and a longest word of `k` letters. Each word fills about `m × k` cells, and each cell reads three others. That is O(n · m · k) time: with the largest inputs, about 400,000 cells.

The space is O(k), for two rows as long as the word.
