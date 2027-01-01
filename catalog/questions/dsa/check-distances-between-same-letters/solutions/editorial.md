## Scan ahead from every letter

Each letter has two copies, but when we meet the first one we don't know where the second is.

The simplest way is to go and look. From each position, read forward until the same letter comes again. Count the letters passed on the way, then compare that count with the letter's entry in `distance`.

A scan that runs off the end started at a second copy. Its pair was already compared, so there is nothing to do.

The picture below walks the second example, `s = "pqrrqp"`. Watch the grid: each row holds the letters read from one start.

<figure data-figure="scan-each"></figure>

It is correct, because every pair is measured from its first copy. But the same letters are read over and over. Twelve reads settle three pairs here, and the scans from second copies find nothing at all. Every scan can run to the end of the string, so this is O(n²) time and O(1) space.

With at most 52 letters that is still fast enough to pass. An interviewer will ask for a single pass.

## Compare gaps to first copies

Turn the scan around. Standing on the second copy, we don't need to read anything again. We only need to know where the first copy was.

So walk the string once and keep a list `first` with one place for each letter of the alphabet. Every place starts at -1, which means "not seen yet". For each letter:

1. If its place holds -1, this is the first copy. Write down the position.
2. Otherwise this is the second copy. Work out how many letters lie between, and compare with `distance`.

The count is one subtraction and one more step. From position 1 to position 4 is a difference of 3, but the third step lands on the second copy itself. Only 2 letters lie between. So the count is `i - first[k] - 1`, where `k` is the letter's index in the alphabet.

Watch the grid in the picture below. The first half of the string only fills in positions. The second half only reads them back.

<figure data-figure="remember-first"></figure>

One wrong count settles the whole question, so the pass can stop there. The next picture shows that on the third example, `s = "ttuu"`, where `distance` asks for 1 letter between the two copies of `t`.

<figure data-figure="first-miss"></figure>

Looking up a value by its key, as we do here with the letter, is the idea behind a hash map. With only 26 possible keys, a plain list does the job.

### Why nothing is missed

Each letter in `s` appears exactly twice. So it is written down once, and compared once, at its second copy. Every pair is checked by the time the pass ends.

Letters that aren't in `s` are never met, so their entries in `distance` are never read. That is what the question asks for.

The usual mistake is to forget the `- 1`. On `s = "mm"` with every entry 0, the two copies touch and the answer is `true`. The plain difference of positions is 1, so the mistaken version returns `false`.

### Cost

Each letter is read once, with constant work, so this is O(n) time. The list `first` always has 26 places, however long the string is, so it is O(1) space.
