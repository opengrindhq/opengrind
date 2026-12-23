## Choose a letter for each digit

With two digits, two nested loops would do: one over the first digit's letters, one over the second's. Three digits need a third loop. But the code can't know how many digits will come, so it can't know how many loops to write.

Look at what each loop does. It puts in one letter for one digit, then leaves the rest of the word to the loop inside it. Every level does the same job, one digit further along. So one function can do it, by calling itself for the next digit.

`choose(position, word)` tries each letter of the digit at `position`. It puts the letter in the word and calls itself for `position + 1`. When no digit is left, the word is finished, and it keeps a copy.

The picture below runs this on `"43"`. Follow the lines down from the top: each one is a letter put in. A green box has a letter for both digits, so it is a word of the answer. Watch what happens after each green box. The search goes back up to the nearest box that still has a letter to try.

<figure data-figure="one-letter-each"></figure>

Going one way until the word is finished, then stepping back to change the last choice, is called backtracking.

### Take the letter back out

The whole search shares one word. That saves copying it for every letter, but it needs care. A letter put in must come out before the next one goes in.

The picture below runs a version that forgets this, on the single digit `"6"`. Watch the shared word grow when it should go back to empty.

<figure data-figure="letter-stays"></figure>

For the same reason, keep a copy of a finished word, not the shared word itself. The shared word changes again right after.

### Why nothing is missed or repeated

Take any word of the answer. Its first letter names one line from the top, its second letter names one line from there, and so on. So exactly one path ends at it. The search tries every letter at every level, so it walks that path. It walks each path once, so no word comes twice, even when a digit repeats.

### The traps

With no digits, the answer is an empty list. But the function would see that no digit is left and keep the empty word, returning `[""]`. So check for empty input first. The test `empty-digits` catches this.

The keys 7 and 9 have four letters, not three. A key table that drops the `s` fails on `seven-alone`.

### Cost

Each digit has at most four letters, so `n` digits make at most 4^n words. Copying out a word takes `n` steps. That is O(n × 4^n) time, and the boxes above the last level add less than that.

No method can beat this in the worst case, because the answer itself is that long. Besides the answer, the search holds one word and one open call per digit, so the extra space is O(n).
