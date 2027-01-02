## One pass over the letters

Typing one letter is easy. The hard part is where two letters meet. Type `a` then `b` with nothing between them and you get `222`, which is also how you type `c`. So every letter has to be checked against the letter before it.

### Search the keys each time

The simplest way is to look for each letter on the phone. Check key 2, then key 3, and so on, until one holds it. Its place on that key is the number of presses. Then find the letter before it, going back over any spaces, and search for its key too.

This works, but it repeats itself. A string of 100,000 `z`s goes past all 26 letters for every `z`, then again for the `z` before it. That is about 5.2 million letters checked. The gaps between letters are crossed twice too, once forward and once back.

### Fill in all 26 letters first

A letter's key and presses never depend on the string. So work them out once, before reading it.

The picture below does this one key at a time. Watch what changes at key 7.

<figure data-figure="fill"></figure>

A store like this, where each letter leads straight to its answer, is called a lookup table.

This saves a search of up to 26 letters every time. It does not change how the time grows, because 26 is a fixed number.

### Remember one key

To decide on a `#`, we need only one fact about the past: the key of the last letter typed. Call it the key before. Each new letter compares its own key with it, and then takes its place.

A space types nothing, so it must leave the key before alone.

The picture below types `ab cd`. Watch the two boxes at the space, and again at the letter after it.

<figure data-figure="walk"></figure>

### Why it's correct

Only letters change the key before, so it always belongs to the nearest letter on the left, however many spaces lie between. That letter is the neighbour once the spaces are dropped. So a `#` goes in exactly when two neighbours share a key.

On different keys the digit itself changes, which already shows where the next letter starts.

The first letter has no neighbour, so the key before starts empty and matches nothing. A string of only spaces never writes anything, and the answer is an empty string.

### The trap: a space as a fresh start

It is tempting to forget the key before at a space, as if a new word began. The picture below runs that version on the same string.

<figure data-figure="forget"></figure>

The space is not in the output, so it can't keep `b` and `c` apart. Only a `#` can.

### Cost

Filling in the letters takes 26 steps, whatever the string is. Then each character takes one look, one comparison and at most five characters of output: a `#` and four presses. So this is O(n) time for `n` characters.

Besides the result, we keep 26 entries and one key. That is O(1) extra space. The result itself can reach almost five times the length of the string, as it does when every letter is `z`.
