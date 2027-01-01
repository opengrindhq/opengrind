## Read on from every start

What's hard here: a substring must pass two tests at once. It may hold no consonant, and it must hold all five vowels. The simplest way is to check both while reading on from each start.

Keep a set of the vowels read so far. Add one letter at a time, and count one substring at every letter where the set holds all five. Stop at a consonant, because every longer substring would hold it too.

The picture below runs this on `ubaeioua`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-start"></figure>

No good substring is skipped, so the count is right. But each start may read to the end of the word, which is O(n²) time. The set never holds more than five letters, so it is O(1) space.

A word here has at most 100 letters, so at most 5,050 substrings. This version is fast enough for that. For a much longer word, we want one pass.

## Last-seen position of each vowel

Now look down a column of the grid instead of along a row. A column is one end. The question becomes: how many starts work for this end?

Two things limit the start:

- **It can't be too early.** A start before the last consonant would put that consonant inside. So the first start that works is `run_start`, the place just after it.
- **It can't be too late.** The last `a`, `e`, `i`, `o` and `u` must all be inside. So the last start that works is `earliest`, the smallest of those five places.

Every start between the two works, and both ends count. That is `earliest - run_start + 1` starts.

So keep the last place of each vowel, with -1 for one not seen yet. At a vowel, update its place and add the starts that work. If a vowel is still at -1, add nothing. At a consonant, move `run_start` past it and set all five places back to -1.

In the picture below, each step settles a whole column. Watch the purple entry, the earliest of the five. The green cells reach down to exactly that row.

<figure data-figure="last-places"></figure>

The `b` ends the starts 0 and 1 for good, so both rows are crossed out in every later column. The last two columns add 1 and 2, which makes 3.

This is a form of the sliding window technique. Between two consonants, both limits only ever move forward.

### Why nothing is missed

Every substring has one end, so it sits in exactly one column. There it is counted when its start is from `run_start` to `earliest`. Those are exactly the substrings with no consonant and all five vowels.

### Three traps

- **Letting a consonant sit inside.** On `aeixiou` all five vowels appear, but the `x` splits them into `aei` and `iou`. The answer is 0.
- **Moving `run_start` but keeping the old places.** In `ubaeioua`, the first `u` would still count after the `b`. At the `o`, `earliest` would be 0, and the sum 0 − 2 + 1 takes 1 away. The total comes out as 2, not 3.
- **Adding 1 for each end.** Many starts can work for one end. On `uuuuuaeiooo` that returns 3, but the answer is 15.

### Cost

Each letter changes one place, or resets five, and takes the smallest of five. That is constant work, so the whole pass is O(n) time. We store five places and a few numbers, so it is O(1) space.
