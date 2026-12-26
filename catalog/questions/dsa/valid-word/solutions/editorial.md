## One pass over the word

Each rule is easy on its own. The care goes into what a character counts as: a digit is allowed, but it is neither a vowel nor a consonant.

A first try might take one rule at a time. Check the length. Then read the word to look for a symbol, read it again for a vowel, and once more for a consonant. That is correct, but it can read the word three times.

One reading is enough, because each character tells us everything it can the moment we read it. A symbol makes the word invalid. A vowel settles the vowel rule, and a consonant settles the consonant rule. This saves two readings, though the time still grows in step with the length.

So we keep two flags, which are values that are true or false. One says whether we have read a vowel, and the other whether we have read a consonant. Both start at false. After the length check, we take each character in turn:

1. A digit is allowed and changes nothing.
2. Anything else that is not a letter is a symbol, so we return false at once.
3. A letter is a vowel if it is `a`, `e`, `i`, `o` or `u`, in either case. Any other letter is a consonant. We set its flag to true.

At the end, the word is valid when both flags are true.

The picture below reads `Seed7`. The two columns are the two flags. Watch each one turn true once and then stay true.

<figure data-figure="walk"></figure>

The next picture reads `ab#`. Both flags are true before the last character, and the answer is still false.

<figure data-figure="symbol"></figure>

### Why it's correct

A flag turns true only when we read a letter of its kind, and it never turns back. So at the end it says exactly whether the word has one. If the loop reaches the end, no character was a symbol. With the length check, that covers all four rules.

The order of the questions matters. A consonant is whatever is left over, and that is only true once digits, symbols and vowels are ruled out.

### The traps

**Taking a digit for a consonant.** Asking only "is it a vowel?" leaves digits among the consonants. The picture below runs that mistake on `1a2`, which has no consonant.

<figure data-figure="digit-mistake"></figure>

**Missing capital vowels.** The rule counts vowels in either case. The picture below looks for lower-case vowels only, on `Eb9`.

<figure data-figure="capital-mistake"></figure>

**Forgetting the length.** `ab` has a vowel and a consonant, but only two characters, so it is invalid.

**Taking `y` for a vowel.** The statement lists five vowels, and `y` is not one of them. So `rhythm` has no vowel and is invalid.

### Cost

We read each character at most once and do a fixed amount of work on it. For a word of n characters, the time is O(n). We keep only two flags, however long the word is, so the extra space is O(1).
