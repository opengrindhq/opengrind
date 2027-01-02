## Check each word's ending

Seeing that a word ends with `ing` is easy. The care goes into two things: when an ending must stay, and how to remove letters without moving the rest of the text each time.

The plain way edits the text in place. Find an ending, remove it, and slide everything after it to the left. Each removal can move almost the whole text. With 16,000 short words that all lose an ending, that is hundreds of millions of moves.

But a word's new form depends only on its own last letters. So we never need to edit the old text. We can look at each word once and build a new text from the results:

1. Split the text at its spaces to get the words.
2. For each word, check the endings `ing`, `ed` and `ly` in turn.
3. If the word ends with one and at least one letter comes before it, keep only the letters before it. Then go to the next word.
4. If no ending can be removed, keep the whole word.
5. Join the new words with single spaces.

The picture below runs this on the first example. Watch the grid: a green box ends the checks for that word.

<figure data-figure="check-endings"></figure>

An ending is also called a suffix, and this kind of check is a suffix check.

### Words that are exactly an ending

The word `ed` ends with `ed`, but removing it would leave nothing. The rule asks for a letter before the ending, so the code counts them: the word's length minus the ending's length. That count must be more than zero. The next picture runs the second example, where every word is exactly an ending.

<figure data-figure="only-an-ending"></figure>

### Why it's correct

The endings finish in three different letters: `g`, `d` and `y`. A word has one last letter, so at most one ending can match it. That means the order of the checks doesn't matter, and stopping at the first match misses nothing.

Each word loses at most one ending. In the third example `singing` becomes `sing`, and we stop there. Checking `sing` again would give `s`, which is wrong.

One near miss treats an ending as a set of letters. It removes last letters for as long as each is `e`, `d`, `l` or `y`. On `need` it goes one letter too far, as the last picture shows. It also never removes `ing`, because `g` isn't in its set.

<figure data-figure="wrong-letters"></figure>

### Cost

Let n be the length of the text. Splitting, copying and joining each touch every letter a fixed number of times. The three checks look at no more than seven letters of a word. So the time is O(n), even for one word of almost 100,000 letters. The words and the new text hold at most n characters each, so the space is O(n).
