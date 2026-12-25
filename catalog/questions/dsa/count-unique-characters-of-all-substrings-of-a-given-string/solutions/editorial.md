## Count letters in every substring

The same letter can be unique in one substring and repeated in the next, longer one. So no single count of the string tells us the answer. The plain way is to look at every substring.

Fix a start, and move the end one letter at a time. Keep a count of each letter, and keep `unique`, the number of letters whose count is exactly one:

- **A letter's first copy** makes `unique` go up by one.
- **Its second copy** makes `unique` go down by one.
- **Any later copy** changes nothing. The letter had already stopped being unique.

Add `unique` to the total after every letter. The picture below runs this on the third example, one substring for each cell of the grid.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the total is right. But 100,000 letters make about 5 billion substrings. That is O(n²) time, which is too slow. The space is O(1), for 26 counts.

## Count each position's share

Turn the question round. Each 1 in the total is one letter standing alone in one substring. So don't ask how many letters are unique in a substring. Pick one copy of a letter, and ask in how many substrings it is alone.

Only the nearest copies of the same letter matter, one on each side. The picture below shows this for the middle `A` of the fourth example.

<figure data-figure="one-copy"></figure>

Starts and ends are chosen freely, so we multiply them. Adding up this product for every position gives the answer. This is called contribution counting: each item adds its own share to the total.

### Do it in one pass

Reading left to right, we don't know yet where the next copy is. So we settle one column of the grid at a time: all the substrings that end at position `i`. Let `running` be the sum of their unique counts. Each substring in the column is one from the column before with a letter added, or the new letter alone. So we only work out the change.

For each letter, keep `p1` and `p2`, the positions of its last two copies. A copy that doesn't exist is at -1. When the letter comes again at `i`, the column changes in two ways:

- **Starts after `p1`:** the new copy is alone. That gains `i - p1`.
- **Starts after `p2`, up to `p1`:** the copy at `p1` was alone, and now there are two. That loses `p1 - p2`.

A start at `p2` or before already had two copies, so nothing changes there. Every other letter keeps its count too.

In the picture below, watch the green cells. A copy's block opens in green at its own column. It closes in red, on the same rows, when the next copy arrives.

<figure data-figure="one-pass"></figure>

The columns add up to 1, 3, 6, 6, 5 and 5, which makes 26.

### Why it is right

Every substring ends at one position, so it sits in exactly one column. Adding a letter at the end can change only that letter's own count. The two rules cover every start where that happens. So `running` is right at every step, and so is the total.

### Two traps

- **Forgetting the loss.** A block that never closes counts substrings holding two copies. On `QRQ` that gives 9, but the answer is 8.
- **Using 0 for a missing copy.** Then a start at position 0 is never counted. On `Q` that gives 0, but the answer is 1. Use -1.

### Cost

Each letter costs two subtractions and two additions, so the time is O(n). We keep two positions for each of 26 letters, so the space is O(1).
