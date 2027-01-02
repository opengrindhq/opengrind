## Look up each letter and walk

The message tells us which letters to type, but the cost depends on where they sit. So for every letter we need its position on the keyboard first.

### The plain way

Search for it. For each letter, read the keys from position 0 until the letter turns up. Then add the cost of the slide from where the finger is, and move the finger there.

The picture below does only the searching, for the second example, `message = "wizard"`. Watch the grey keys: they have been read already.

<figure data-figure="search-each-time"></figure>

This is correct, but one search can read all 26 keys. A message of 100,000 letters can take 2.6 million reads. That still fits the time limit. Yet almost all of it is repeated work.

### Note the positions once

The keys never move during the message. So each letter has one fixed position, and we can write all 26 down before typing.

Call these notes `pos`. They map a letter to its position, so one lookup replaces a search. Notes like these are called a lookup table. The Python and JavaScript code uses a hash map. The C++ and Java code uses an array of 26 numbers, one for each letter.

Now keep two numbers: `cur`, where the finger is, and `total`. Both start at 0. For each letter:

1. Look up its position, `nxt`.
2. Add the cost of the slide, `|nxt - cur|`.
3. Set `cur` to `nxt`, because the next slide starts there.

Watch the grid in the picture below. Each cost is the difference between two neighbouring positions in its top row.

<figure data-figure="walk"></figure>

### Why it's correct

Typing a letter takes exactly one slide, and its two ends are both known: `cur` and `nxt`. We add each slide once, in message order. Nothing else costs anything, so the total is the answer. A letter typed twice in a row gives a slide of 0, with no special case.

The first slide is the one people lose. It is tempting to begin with the finger on the first letter, since there is no earlier letter to measure from. The next picture shows what that leaves out.

<figure data-figure="first-slide-missing"></figure>

The shortest test that catches it types only `a`, which sits at position 25. The right answer is 25, and this idea returns 0.

Forgetting the absolute value goes wrong too. Slides to the left would then be taken off, and the sum would collapse to the last letter's position. On the first example, `cab`, that gives 24 when the answer is 26.

### Cost

Noting the positions takes 26 steps. Each letter of the message then takes one lookup and one sum. With `n` letters in the message, that is O(n) time.

Searching is O(n) as well, because 26 doesn't grow with the message. What we save is up to 26 reads for each letter, not a better class of growth. With a longer row of keys, the saving would grow too.

The notes always hold 26 positions, so the space is O(1).
