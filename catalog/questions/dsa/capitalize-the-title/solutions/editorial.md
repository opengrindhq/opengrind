## Decide each word's case

The rule is short, but it can't be applied to a letter alone. A letter's case depends on where it sits in its word, and on how long that word is. When you read the first letter of a word, you don't know its length yet.

The plain way asks both questions again for every letter: where does my word start, and how many letters does it have? That measures the same word once for each of its letters. A single word of 100 letters would take about 100 × 100 = 10,000 looks.

One measurement per word is enough, because the word's length settles the case of all its letters at once. So the title can be handled one word at a time:

1. Cut the title at its spaces to get the words.
2. Count the letters of a word. If it has one or two, make them all lower case.
3. Otherwise, make its first letter upper case and every other letter lower case.
4. Join the changed words with single spaces.

A long word needs both halves of step 3. In `mAKE` from the first example, the first letter becomes upper case and the other three become lower case, as the picture below shows.

<figure data-figure="one-long-word"></figure>

The next picture runs the whole plan on `to BE or NOT`. Watch the box named letters: it holds the number of letters, and that number picks the rule.

<figure data-figure="fix-words"></figure>

### Why it's correct

Every word is either short or long, so exactly one rule fits it. That choice uses the word's own length and nothing else. A word's place in the title and the words around it never matter, so fixing words one by one can't spoil another word. Joining puts a space only between two words, so none is added at either end.

Three slips are easy to make:

- **Calling only one-letter words short.** The cut-off is two letters, not one. The picture after this list runs this slip on `IT is ON`, where every word has two letters.
- **Giving every word a capital.** On `a AM` that returns `A Am`. The right title is `a am`, even though `a` comes first.
- **Changing only the first letter.** `NOT` would stay `NOT`. The rest of the word may hold capitals, so it has to be made lower case too.

<figure data-figure="wrong-cutoff"></figure>

### Cost

Let n be the length of the title. Each letter is read a fixed number of times: to find the words, to count, and to write the new letter. So the time is O(n), and a word of 100 letters now takes a few hundred looks. The list of words and the new title each hold at most n characters, so the space is O(n).

You could write the letters straight into the new title and keep no list of words. That saves memory, but the new title itself still takes O(n).
