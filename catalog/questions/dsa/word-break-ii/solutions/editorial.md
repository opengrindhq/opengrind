## Plain backtracking

A word that fits at the front may lead to several sentences, or to none. You can't tell which until you have cut the rest.

So no word is safe to pick, and none is safe to skip. Always taking the longest one fails on `applepie` with `apple`, `applepie` and `pie`. It returns `applepie` and never finds `apple pie`.

Instead, try every word that fits. After it, what is left is the same question on a shorter string. So `go(start, pieces)` tries each piece that begins at `start`. If the piece is a word, it goes on from where the piece ends. When `start` reaches the end of the string, `pieces` is a full sentence, and we save it.

Trying a choice, following it, then going back for the next one is called backtracking. The picture below runs it on `intoheart`. Watch the two blue circles.

<figure data-figure="calls"></figure>

It is correct because every sentence begins with some word at the front, and all of those are tried. The same holds at each start after it.

Both `in to` and `into` end at position 4, so everything after 4 is searched twice. A string of `a`s with a `b` at the end shows how bad this gets. With the words `a` and `aa`, there is no sentence at all, yet every way to cut the `a`s is tried.

With `n` letters there can be about 2ⁿ calls, and each may copy up to `n` pieces. That is O(n · 2ⁿ) time. The calls waiting on each other each hold their own `pieces`, so the space is O(n²) besides the answer. At 20 letters this still runs in time.

## Memoize the sentences for each position

The ways to cut the letters from a position to the end depend only on those letters, not on the words before them. So work them out once for each start, and keep them.

Now a call returns something: `ways_from(start)` gives every way to cut the rest, each as a list of pieces. Take a word that fits at `start`, and get the ways from where it ends. Put the word in front of each one. Do this for every word that fits, and you have all the ways from `start`.

Step through the picture. The arrow goes from the box being read to the box being built. Watch for `into`: it ends at 4 again, box 4 is already full, and nothing is searched below it.

<figure data-figure="boxes"></figure>

Keeping answers in a table so a repeated call can read them is called memoization.

### Why it's correct

Every sentence from `start` is a first word, then a way to cut what is left. The loop tries every first word, and the box after it holds every way for the rest. Two different ways differ at some piece, so none is built twice.

Two slips break it:

- **Mixing up the two empty answers.** At the end of the string there is one way, with no pieces: `[[]]`. At a dead end there are no ways: `[]`. If the end returns `[]`, there is nothing to put the last word in front of, and every answer comes out empty.
- **Using each word only once.** On `catcat` with `cat` and `dog`, that returns nothing. The answer is `cat cat`.

Keep the empty boxes too. A dead end that isn't remembered is searched again every time.

### Cost

There are `n` starts, and each tries up to `n` pieces. Cutting and hashing a piece reads up to `n` letters, so the search is O(n³), whatever the words are.

Building the ways comes on top. Say there are `A` sentences. Every way in a box is the tail of at least one sentence, and a sentence has at most `n` tails of at most `n` pieces. So the ways take O(n² · A) time and space.

`A` itself can reach 2ⁿ⁻¹, when every piece is a word. No method avoids that, because the answer is that long. What the boxes save is the repeated work: the string of `a`s with a `b` now takes O(n³), where the plain search grew exponentially.
