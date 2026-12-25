## Tally the plate and each word

Seeing whether a word has a letter is easy. But a plate can hold the same letter twice, and then one copy in the word is not enough. The question is never "is it there?", but "are there enough?".

One way is to cross letters off. For each letter of the plate, find a copy in the word and strike it out, so it can't serve twice. That works, but it searches the word again for every letter of the plate.

Which copy we strike never matters. Only how many copies there are does. So count the letters instead.

### Count the plate

The plate is the same for every word, so count it once, before reading any word. Turn each letter into lower case, and skip anything that isn't a letter.

The picture below does this for the fourth example. Watch the capital `T` and the small `t` add to the same count.

<figure data-figure="tally"></figure>

### Compare each word

Now count a word's letters the same way. The word completes the plate when none of its counts is below the plate's.

We want the shortest such word, so keep the best one so far. A word that isn't shorter than the best can't replace it. We can skip that word without counting it.

The picture below goes through the six words. Watch for a count below the one in the top row, and for the words that are crossed out uncounted.

<figure data-figure="compare"></figure>

### Why it is correct

If a word has too few copies of some letter, it doesn't complete the plate. If no count is too low, every letter on the plate gets a copy of its own. Extra letters do no harm. So comparing counts gives the right verdict for each word.

A skipped word is at least as long as the best one, so it is never a better answer. On a tie, the best word came earlier in the list, and the earlier word must win. That is why a word replaces the best only when it is strictly shorter. With "no longer than" instead, the fourth example would return `test`, not `tent`.

A plate with no letters needs nothing. Every word completes it, so the first of the shortest words wins.

### The trap: is it there, or are there enough?

It is tempting to keep the plate's letters in a set and ask only whether each one appears in the word. The next picture does that on the same words.

<figure data-figure="only-appears"></figure>

It keeps `tape`, which has one `t` where the plate needs two. Then `tent`, the right answer, is no shorter than `tape`, so it is turned away.

### Cost

Take a plate of `P` characters and `W` words of at most `L` letters. The plate is read once. Each word is read at most once, and comparing its counts takes at most 26 checks. So the time is O(P + W × (L + 26)).

There are 26 counts for the plate and 26 for the current word, however long the list is. The extra space is O(1).

Keeping how many there are of each kind of item is called frequency counting. It fits whenever the order of the items doesn't matter, only how many there are.
