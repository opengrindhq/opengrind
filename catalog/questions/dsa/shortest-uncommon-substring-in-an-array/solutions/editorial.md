## Check every substring against every other string

A string of 20 letters has up to 210 substrings. We want the shortest one that no other string contains, and we can't tell which that is by looking at one string alone.

The direct way is to ask. Take one string and try its substrings, shortest first. Search for each one inside every other string. If no other string contains it, it is uncommon.

One uncommon substring doesn't end the search. Another of the same length may come earlier in the alphabet. So finish the length, then take the alphabetically first of those that passed. If no length gives one, the answer is empty.

The picture below runs this on the fourth example: `acb`, `aa` and `a`. It calls a substring a piece. The lower row lists every search we make.

<figure data-figure="check-pieces"></figure>

The answers are right, but the work repeats. The piece `a` was searched for four times, once at each place it appears.

With `n` strings of length `L`, there are about `n × L²` pieces. Each is searched for in up to `n` strings, and one search can take `L²` steps. That is O(n² L⁴) time. Besides the answer, we keep only the few pieces that passed.

## Count how many strings hold each substring

All those searches ask the same thing about a piece: who else has it? One number answers that for every string at once.

**A piece of a string is uncommon exactly when only one string in the list contains it.** That one string must be the string we took it from.

So go through the strings once and keep a count for each piece, in a hash map. First put the pieces of a string in a set, which keeps one copy of each. Then add one to the count of everything in the set. The picture below fills the counts for the same three strings.

<figure data-figure="count-strings"></figure>

Now each string can find its answer without looking at the others. Sort its pieces by length, then alphabetically within a length. Read their counts in that order, and stop at the first count of one. If there is none, the answer is empty.

Watch the first row below. Both `b` and `c` have a count of one, and `b` is read first.

<figure data-figure="first-alone"></figure>

### Why it's correct

The count includes the string itself, so it is never below one. A count of one means no other string has the piece. A higher count means some other string does. Two equal strings are counted separately, so each of their pieces has a count of at least two.

The order does the rest. Everything before the chosen piece is shared. Everything after it is longer, or as long and later in the alphabet.

The set matters. In `["abab", "cd"]`, the letter `a` appears twice, but only in one string. Adding one for every appearance gives it a count of two and hides the right answer.

### Cost

Each string has at most `L(L + 1) / 2` pieces, and building or looking up one takes up to `L` steps. That makes O(n L³) time. Sorting the pieces of each string adds a factor of about `log L`. For 100 strings of 20 letters, there are at most 21,000 pieces to count.

The sets and the map hold up to `n × L²` pieces. Their letters take up to `L` times that.
