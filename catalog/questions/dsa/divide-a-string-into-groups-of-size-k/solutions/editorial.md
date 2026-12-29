## Cut a group off the front, keep the rest

Every group but the last is easy: it is just the next `k` letters. The last one may run short, and then it needs the right number of fill letters.

The most direct way is to do what you would do with scissors. Cut the first `k` letters off the front, and keep the rest. The next group is at the front again, so repeat until nothing is left. If a group comes out short, add the letters it is missing.

The picture below does this on `s = "blanket"` with `k = 3`. Watch the purple letters: they are copied into a new string after a cut.

<figure data-figure="cut-front"></figure>

The answer is right, but the copying is wasted work. In most languages, taking the rest of a string writes those letters out again. A letter near the end is copied after every cut before it.

Call the length of the string n. There are about n / k cuts, and each copies up to n letters. That is O(n² / k + k) time, where the last k covers the fill letters. With `k = 1` it is O(n²). The groups and the newest rest take O(n + k) space.

## Pad once, then cut into equal pieces

Nothing forces us to shorten the string. Group starts are `k` places apart, so an index can jump from one to the next. Only the short group at the end still needs care.

We can deal with that before cutting. If the length is a multiple of `k`, every cut is full. So how many fill letters does it take to get there?

<figure data-figure="count-fill"></figure>

The remainder `n % k` counts the letters left over after the full groups. They need `k - n % k` more to fill their group. The code takes one more `% k` of that, for a reason we come to below.

Add those letters once. Then start `i` at 0, cut `k` letters, and jump `k` places. This is often called splitting into chunks, or chunking.

<figure data-figure="cut"></figure>

### Why it's correct

The groups start at 0, `k`, `2k` and so on, so each begins where the one before it ended. No letter is skipped or used twice. The padded length is a multiple of `k`, so the last cut ends exactly at the end of the string. The fill letters come after all of `s`, so only the last group can hold them.

### When the string already fits

If the length is a multiple of `k`, the remainder is 0. Then `k - 0` is `k`, which is a whole extra group. The picture below makes that mistake on `s = "abcdef"` with `k = 3`.

<figure data-figure="extra-group"></figure>

The outer `% k` in `(k - n % k) % k` fixes it. It turns `k` into 0, and leaves every smaller number as it was.

### Cost

Each letter is copied once into the padded string and once into its group. The padding is always fewer than `k` letters. So the time is O(n + k), and the padded string and the groups take O(n + k) space.

The `k` matters when it is larger than the string. One letter with `k = 100` still returns 100 letters.
