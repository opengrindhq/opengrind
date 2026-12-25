## Remove every block of words

Some words may have been added, but we don't know where, or even to which sentence.

The second part is easy. Only the longer sentence can hold extra words, so split both into words and look at the longer one. Adding a run of words to the shorter sentence is the same as cutting a run out of the longer one. So try every cut, and see if one leaves exactly the shorter sentence.

The picture below runs this on the fourth example. In the grid, the row is the place where the cut starts, and the column is the place it stops before.

<figure data-figure="every-cut"></figure>

It is correct, because every possible cut is tried, the empty one too. With `n` words in the longer sentence there are about n²/2 cuts, and checking one reads up to `n` words. That is O(n³) time and O(n) space. At 50 words it still runs fast, but most of the work is wasted.

## Match from both ends of the shorter list

Look at what the last step above kept: the start of the shorter sentence, then its end. An added run splits the shorter sentence in two, and changes neither part.

So match words from the start for as long as they agree. Then match the words that are left from the end. If every word of the shorter sentence gets matched, whatever lies between the two parts in the longer sentence is the added run. Moving in from both ends like this is called two pointers.

In the picture below, each row cuts the extra words out at another place. Watch the first word that differs: it leaves only one row to check.

<figure data-figure="both-ends"></figure>

### Why one place is enough

Say the first `front` words match and the next one differs. A cut further right keeps that wrong word, so it fails. A cut further left hands more words to the end, on top of those it already had to match. So if any cut works, the one right after the matching start works too.

The next picture shows a "no": `we like tea` against `we really like green tea`. Every short word appears, and in order. But `really` and `green` go in at two places, and only one run is allowed.

<figure data-figure="two-places"></figure>

### Two traps

**Counting a word twice.** In the second example, `red` against `red red red`, the only word matches from the start. It would match from the end as well, for a count of 2 words out of 1. So the end may only match the words the start left over, which the code calls `rest`. Here `rest` is 0, and the end is never read.

**Matching letters.** Take `tree tall` and `trees are tall`. Letter by letter, `tree` matches from the start and ` tall` from the end, so a letter scan says yes. But the `s` was joined onto `tree`, which isn't allowed. Compare whole words.

### Cost

With `n` words across both sentences, splitting reads each sentence once, and each word of the shorter one is matched at most once. That is O(n) time. The two word lists take O(n) space.
