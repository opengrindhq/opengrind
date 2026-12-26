## Single pass, keep the rest

Finding a vowel is easy. The question is what happens to the characters after it once it is gone.

### Delete them one at a time

The direct way is to find a vowel, delete it from the string, and carry on until none is left. Each deletion closes a gap, so every character after it moves one place to the left.

That is correct, but it moves the same characters again and again. Take a string of 10,000 vowels, deleted from the front. The first deletion moves 9,999 characters, the next 9,998, and so on. That is about 50 million moves, or O(n²) time.

It also sets a trap. After a deletion, the next character slides into the place you just read. Step forward as usual and you never look at it. On `AEIOU`, that slip returns `EO`.

### Build the answer instead

Whether a character goes depends on that character alone, not on its neighbours. So nothing has to move: read the string once, and write the characters you keep into a new string, `out`.

For each character, look it up in a list of the ten vowels, five lowercase and five uppercase. If it is there, skip it. If not, add it to the end of `out`.

The picture below runs this on the first example. Watch `out`: it only ever grows at the end.

<figure data-figure="one-pass"></figure>

### Why it is correct

Every character is looked up exactly once, so no vowel gets through and nothing else is lost. Kept characters are added in the order they are read, so they stay in order.

If every character is a vowel, nothing is added. The next picture shows this on the third example. The answer is an empty string, and no special case is needed.

<figure data-figure="nothing-left"></figure>

### Two near misses

The first lists only the lowercase vowels. To the code, `O` and `o` are different characters, so an uppercase vowel stays in. The picture below shows it on `Queue Ouija`.

<figure data-figure="uppercase-kept"></figure>

The second splits the string into words and joins them before the pass. That loses the spaces, and a space is not a vowel. On `a e i o u b`, the answer keeps all five spaces.

<figure data-figure="spaces-lost"></figure>

The letter `y` is not one of the five vowels here, so `Sky` comes back unchanged.

### Cost

Each of the `n` characters is compared with at most ten vowels, which is constant work. So the pass takes O(n) time: at most 100,000 comparisons for 10,000 characters. `out` can be as long as the string when nothing is skipped, so it needs O(n) space. Keeping some items and skipping the others in one pass like this is called filtering.
