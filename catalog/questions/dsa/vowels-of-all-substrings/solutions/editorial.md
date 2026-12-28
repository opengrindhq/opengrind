## Count the vowels in every substring

Counting the vowels in one string is easy. Here every substring needs its own count, and a long word has billions of substrings.

The plain way is to visit them all. Fix a start, and move the end one letter at a time. Keep `vowels`, the number of vowels between the two. It goes up by one when the new letter is a vowel. After every letter, add `vowels` to the total.

The picture below runs this on `euro`, the fourth example. Each cell of the grid is one substring, and each step fills one cell.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the total is right. But 100,000 letters make about 5 billion substrings. That is O(n²) time, which is too slow. The space is O(1), for two counts.

Look at where the work goes. The `u` is counted in `eu`, in `eur`, in `euro`, and three more times from the next start. We keep finding the same vowel again.

## Add each vowel's share of the substrings

Turn the question round. Don't ask how many vowels a substring holds. Pick one vowel, and ask how many substrings hold it. That is its share of the total.

The picture below picks the `u` of `euro` and works out its share.

<figure data-figure="one-vowel"></figure>

A substring holds the vowel at position `i` when it starts at `i` or before, and ends at `i` or after. Counting from 0, that leaves:

- **`i + 1` starts,** the positions 0 to `i`.
- **`n - i` ends,** the positions `i` to `n - 1`.

Any start goes with any end, so the share is `(i + 1) × (n - i)`. Add the shares of all the vowels, and we have the answer. This is called contribution counting: each item adds its own share to the total.

The picture below does this in one pass over `euro`. Watch the grid: each vowel is written into every substring that holds it.

<figure data-figure="one-pass"></figure>

### Why it is right

Compare the two grids. Brute force writes 3 for the whole word, and the one pass writes `e u o` in the same cell. Every cell ends up with one letter for each vowel its substring holds. So both ways add up the same grid. Brute force goes cell by cell, and the one pass goes vowel by vowel.

A substring with three vowels is counted three times. That is what the question asks for.

### Traps

- **One start too few.** The vowel's own position is a start too. With `i` in place of `i + 1`, a vowel at the front adds nothing. On `abcdefg` that gives 12, but the answer is 22.
- **One end too few.** With `n - i - 1`, a vowel at the end adds nothing. On `bcdfe` that gives 0, but the answer is 5.
- **A total that overflows.** A word of 2,500 letter `e`s has a total of 2,607,292,500, past the 32-bit limit of 2,147,483,647. In a long word a single share can pass it too. So in C++ and Java, use 64-bit numbers for the product as well as the total.

### Cost

Each letter costs one vowel check and at most one product, so the time is O(n). We keep only a few numbers, so the space is O(1).
