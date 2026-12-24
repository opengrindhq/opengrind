## Try every split with no saved answers

A word that fits is not always a word worth taking. It may use up letters that a better word needs.

The tempting shortcut is to walk along the string and always take the longest word that starts here. The picture below runs that on `abcdef` with the words `abcd`, `ab` and `cdef`. Watch what the first choice leaves behind.

<figure data-figure="longest"></figure>

So no single choice is safe, and we try them all. At each position there are two kinds of choice. Leave this letter over, which costs 1. Or take a word that starts here, which costs nothing. Then ask the same question about the rest of the string, and keep the smallest total.

The next picture does this on `abcd` with `abc` and `bcd`. Each box is a position, and its number is the fewest letters left over from there on. Watch the two orange boxes.

<figure data-figure="tries"></figure>

This is correct, because every split is tried. The two orange boxes show the problem. Both ask about position 3, and the second is worked out from scratch.

On 50 letters where every run of letters is a word, each position doubles the work. That is O(2ⁿ) time for a string of `n` letters. Space is O(n) for the calls in progress.

## Keep the best answer for each prefix

What is left over in one part of the string doesn't depend on how we split the other part. So each part needs only one saved number.

A prefix is the first few letters of the string. Let `fewest[i]` be the fewest letters left over in the first `i` letters. Look at how that prefix can end:

- Its last letter is left over. That costs `fewest[i - 1] + 1`.
- Its last letter ends a word. If the word starts at `start`, nothing in it is left over, so that costs `fewest[start]`.

Take the smallest. No letters leave nothing over, so `fewest[0]` is 0.

Step through the picture, on `carpeas` with `car`, `pea` and `as`. An arrow comes from the box each choice reads. Watch the last box, where a word ends but isn't worth taking. A word itself is free, so what matters is the box where it starts.

<figure data-figure="boxes"></figure>

Saving one answer for each prefix, and building longer ones from shorter ones, is called dynamic programming.

### Why nothing is missed

The last letter of a prefix is either left over or the end of a taken word. There is no third case, and we try both. Every box we read is for a shorter prefix, so it is already final.

Always try leaving the letter over, even when a word ends there. If `as` is taken whenever it fits, `carpeas` gives 2, because `p` and `e` are stranded. Leaving the `s` over gives 1.

A different shortcut marks every letter that lies inside any match. Overlapping words break it. On `abcd` with `abc` and `bcd` it returns 0, but only one of them can be taken, so the answer is 1.

### Cost

There are about `n²/2` pairs of a start and an end. Each copies a piece of up to `n` letters and looks it up in a set, a collection that tells quickly whether a word is in it. That is O(n³) time, tiny for 50 letters. Building the set also reads every dictionary word once.

The saved answers take O(n) space, beside the set of words.
