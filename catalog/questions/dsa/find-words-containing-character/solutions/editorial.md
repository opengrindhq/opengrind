## Look through each word for the letter

Any single word is easy to judge. What goes wrong is the rule: which letters to look at, how many copies are enough, and when to stop.

The plain way is to read every letter of every word. A word counts if one of its letters is `x`. The cost is the total number of letters, at most 50 words of 50 letters.

Can we read fewer? A little. **One match settles a word.** Once we see `x`, no later letter can change the answer, so we stop reading that word and go to the next. A word without `x` gives no such shortcut. We must read all of it, because the letter we skipped could have been `x`.

The picture below runs this on `["apple", "banana", "cherry"]` with `x = "a"`. Watch how much of each word is read before its answer is certain.

<figure data-figure="one-word-at-a-time"></figure>

You rarely write the inner loop yourself. Most languages have a search that stops at the first match: `x in w` in Python, `find` in C++, `indexOf` in Java and `includes` in JavaScript.

### Why the answer is right

Every word is looked at, so none is forgotten. Its index is kept exactly when a letter equal to `x` is found, which is the rule in the question. The index is added once per word, so extra copies of `x` can't add it again.

If no word has the letter, nothing is ever added. The code returns the empty list with no special case.

### Three checks that lose a word

Each of these sounds right for a moment. The picture below runs all three on the same words.

<figure data-figure="wrong-checks"></figure>

The first letter isn't special, one copy is enough, and one matching word doesn't end the search.

There is a fourth slip, in languages whose search returns a position. Position 0 is a real match: it means the word starts with `x`. A test such as `indexOf(x) > 0` treats it as a miss and loses `apple`. Compare with `>= 0` in Java, and with `string::npos` in C++.

### Cost

Let `L` be the total number of letters in all the words. The time is O(L), because each letter is read at most once. Stopping early saves reads on some lists, but not in the worst case. When no word has the letter, all `L` letters are read, so no method can promise to do better.

The answer holds `k` indices, which takes O(k) space. Nothing else grows with the input.
