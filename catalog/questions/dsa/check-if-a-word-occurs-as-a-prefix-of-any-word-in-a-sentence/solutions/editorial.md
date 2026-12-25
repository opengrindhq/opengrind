## Compare letter by letter inside the sentence

The search word can turn up in places that don't count, such as the middle of a word. So the first job is to know where each word starts.

A word starts at the beginning of the sentence, or right after a space. The plain way is to walk along the sentence and keep two positions: `start`, the word's first letter, and `end`, the space after it. The last word has no space after it, so its `end` is the length of the sentence.

Only the first letters of a word decide, as many as the search word has. We compare them one at a time and stop at the first that differs. If one differs, no later letter can repair it.

The picture below runs this on `bake the cake` with the search word `ca`. Watch the red letters: one is enough to rule out a word.

<figure data-figure="inside"></figure>

### Why it is correct

The words are met from left to right, and every word before the current one has failed. So the first word that agrees is the answer, and we can stop there. If the sentence ends first, every word has failed, and the answer is -1.

### A word shorter than the search word

Take `q qq qqq` with the search word `qqq`. The first word, `q`, agrees until it runs out, but it has no second or third letter. So it doesn't begin with `qqq`, and neither does `qq`. A check that accepts a word when its letters run out would return 1 here. The answer is 3. So the code compares only when the word is at least as long as the search word.

### Cost

Finding the spaces reads each letter of the sentence at most once. The comparing reads no more letters of a word than the word has. For a sentence of `n` letters and spaces, that is O(n) time in total. A few numbers are kept, so the extra space is O(1).

## Use the built-in check on each word

The first approach is already fast. What's easy to get wrong is the bookkeeping: `start`, `end`, the last word and the short words.

The language can do all of that. Splitting the sentence at its spaces gives a list of words in order. Then a built-in check asks if a word begins with the search word: `startswith` in Python, `startsWith` in Java and JavaScript. It also says no to a word that is too short.

The picture below runs it on the same sentence. The comparing is the same, but no position in the sentence is needed.

<figure data-figure="listed"></figure>

It is correct for the same reason: the list keeps the words in order, so the first word that passes is the answer. Words are numbered from 1, but lists are numbered from 0, so add 1 to a list position.

### Looking anywhere in the word

It is tempting to ask if a word contains the search word. The picture below runs that on `hate tea` with `ate`.

<figure data-figure="anywhere"></figure>

`hate` contains `ate` but doesn't begin with it, and neither does `tea`. The answer is -1, not 1.

### Going on after the first

Another slip is to store the answer and keep reading. The picture below does that on `cat cattle catapult` with `cat`.

<figure data-figure="overwrite"></figure>

All three words begin with `cat`, so the check ends on 3. The answer is 1, so return as soon as one word passes.

### Cost

The time is still O(n), so nothing is saved there. The list holds a copy of the words, which takes O(n) space. That buys shorter code with fewer places to slip. With at most 100 letters, the copy costs almost nothing.
