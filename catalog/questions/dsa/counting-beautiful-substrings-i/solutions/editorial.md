## Count every substring from scratch

Judging one substring is easy. The hard part is how many there are, and how much of the string they share.

The simplest way checks them all. For every start and every end, read the letters between them and count the vowels and the consonants. If the two counts are equal and `k` divides their product, add one to the total.

The picture below does this on `baab` with `k = 2`. The grid has one cell for every substring. Watch the orange letters: each was already read a step ago.

<figure data-figure="rescan"></figure>

It is correct, because every start meets every end. But 1000 letters have 500,500 substrings, and together they hold about 167 million letters to read. That is O(n³) time and O(1) space. Nearly all of it is reading the same letters again.

## Fix the start, keep running counts

A substring and the one that ends a letter later share every letter but the last. So their counts differ by one, in one place. We can keep both counts and add only the new letter.

So fix the start and set both counts to zero. Move the end right, one letter at a time. Each letter adds one to the vowels or one to the consonants, and then the substring can be judged at once. A new start needs empty counts again, because the letters before it are no longer inside.

The picture below fills the same grid this way. Watch the boxes: each step adds one, and they empty only when a new row begins.

<figure data-figure="grow"></figure>

Counts kept up to date like this are called running counts.

### Why it's correct

After each step the counts cover exactly the letters from the start to the end, so the test is the one the question asks for. Every cell of the grid is reached once, so no substring is missed or counted twice.

Unequal counts are no reason to stop. In the picture, `baa` has one vowel too many, yet one more letter makes `baab`, the only beautiful substring.

### Divide the product, not the count

When the counts are equal, it is tempting to check whether `k` divides that shared count. On `aabb` with `k = 4`, both counts are 2, and 4 does not divide 2. But the product is 2 × 2 = 4, which 4 does divide. The answer is 1, and the shortcut says 0.

### Cost

There are `n(n + 1) / 2` substrings, and each costs one letter and one test. That is O(n²) time, about half a million steps for 1000 letters. Only two counts and a total are stored, so it is O(1) space.
