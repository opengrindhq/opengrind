## Pick an unused letter at each position

Three letters are easy to order by hand. With eight, it is hard to be sure that no ordering is missed and none is saved too often.

The simplest way is to try everything. Put any letter in each position, and keep a word only when it uses each letter of the string once. For 8 letters that is 8 choices in each of 8 positions, or 16,777,216 fillings. Only 40,320 of them are kept. That is O(n × n^n) time, most of it spent on words that get thrown away.

Look at how a bad filling starts. The picture below shows every way to fill the first two positions of `abc`. Watch what the crossed starts have in common.

<figure data-figure="two-positions"></figure>

A crossed start can never become a word, whatever comes after it. So check before adding a letter, not after the word is full: only add a letter that is still unused.

### Add a letter, then take it back

Fill the word from left to right. At each position, go through the letters and add an unused one. Fill the rest of the word the same way. Then take the letter back and try the next one.

The whole search shares one word, called `chosen`, and one `used` flag for each letter. The picture below shows them for `xy`. Watch which letters are grey, and when each one is unused again.

<figure data-figure="take-back"></figure>

This is backtracking: make a choice, go on from there, undo it, and try the next one.

### When a letter repeats

The flags belong to pieces, not to letters of the alphabet. In `aab` the first a and the second a each have their own flag. The next picture walks all the choices. Watch the orange boxes: each holds a word that is saved again.

<figure data-figure="choices"></figure>

Nothing extra is needed for repeats. Every ordering of the pieces is one path through the tree, and every position tries every unused piece. So no ordering is missed. Two paths split where they add different pieces, so no ordering is saved twice, even when the words look the same.

### Two ways to lose words

- **Keeping the words in a set.** A set holds each word once. On `aabb` there are 24 orderings, but only 6 different words come back.
- **Skipping a letter equal to the one before it.** The two letters are different pieces, so both must be used.

The picture below runs that skip on `qq`. Watch how long `chosen` gets.

<figure data-figure="skip-equal"></figure>

### Cost

The first position has `n` choices, the next has `n - 1`, and so on down to one. Multiplied together that is `n!`, so there are `n!` words. Saving each one copies `n` letters.

The shorter words on the way add little: for 8 letters the search makes 109,601 calls for its 40,320 words, and each call looks at `n` letters. That is O(n × n!) time. No method can do better, because the answer itself is that long.

Besides the answer, the search holds `chosen`, the flags and at most `n + 1` open calls. That is O(n) extra space. A single letter needs no special case: one choice, one word.
