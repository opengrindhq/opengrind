## One count for each character

The counting is easy. The care goes into the groups: what a capital letter is, what `y` is, and where a space belongs.

A first try might read the string three times: once for the vowels, once for the consonants, once for the spaces. That is correct, but it looks at every character three times.

One reading is enough. Every character is in exactly one of the three groups, so it raises exactly one count. We keep the three counts side by side and update them as we go. This saves two readings. The time grows in step with the length either way.

For each character we ask two questions, in this order:

1. Is it a space? Then the spaces go up by one.
2. If not, it is a letter. In lower case, is it `a`, `e`, `i`, `o` or `u`? Then the vowels go up by one.

If both answers are no, the only group left is the consonants. Changing the letter to lower case first lets five vowels stand for all ten.

The picture below reads `Hello World`. Each row is one character, with the three counts so far beside it. Watch each row: one count goes up, and the other two stay.

<figure data-figure="walk"></figure>

### Why it's correct

Each character raises one count and only one, so none is missed or counted twice. That gives a quick test for any answer: the three counts add up to the length of the string. Here 3 + 7 + 1 = 11.

The space question must come before the consonants. A consonant is whatever is left over, and that is only true once the spaces are gone.

### The traps

**Testing letters as written.** The list `aeiou` holds only lower-case letters, so a capital vowel matches nothing in it. The picture below runs that mistake on `AEIOU`.

<figure data-figure="capitals"></figure>

**Counting `y` as a vowel.** The statement lists five vowels, and `y` is not one of them. The picture below runs the mistake on the third example, `sky  fly`, where the right answer has no vowels.

<figure data-figure="y-counted"></figure>

**Counting a space as a consonant.** Suppose we take the consonants as everything that is not a vowel. On two spaces, `ab`, then two more spaces, that gives 1 vowel, 5 consonants and 4 spaces. Those add up to 10, but the string has 6 characters. Each space was counted twice.

### Cost

Each character is read once. It is changed to lower case and compared with a space and at most five vowels. That is a fixed amount of work, so for a string of n characters the time is O(n). We keep three counts, however long the string is, so the extra space is O(1).
