## Change the last position that can grow

Most strings that sort after `s` contain a palindrome. The hard part is reaching the next good one without walking through the bad ones.

The simplest way is to count upwards: list every string after `s` in order, and stop at the first with no palindrome. For `abcadcb` with `k = 4`, that is the 141st string after it. There are `k^n` strings of length `n`, so at 100,000 letters this never ends.

**A change nearer the end keeps more of `s`, so the answer changes the last position that can take a later letter.** Three questions are left. Which letters may a position take? Which position is the last that can change? What goes after it?

### Look two letters back

Take any palindrome and drop its first and last letter. What is left is still a palindrome. Keep dropping, and you reach one of length 2, like `aa`, or length 3, like `aba`.

So it is enough to avoid those two. A new letter must differ from the letter just before it and from the one two back. Nothing earlier matters.

A common mistake is to check only one letter back. The picture below does that on the second example, `dcb`. Watch the second letter it tries.

<figure data-figure="one-back"></figure>

The right answer there is an empty string. The test `two-back-trap` catches the same mistake: `cab` becomes `cac` when the answer is `cad`.

### Find the position to raise

Now start at the last position of `s` and move left. At each one, look for the smallest later letter that differs from the two before it. The first position that has one is where we stop.

The picture below does this for the third example, `abcadcb`. Each blank cell is a later letter that could go in that position. Watch the crosses use up a column. The grey columns on the left are the ones we never had to try.

<figure data-figure="scan"></figure>

The letters after the position we are trying don't matter yet, because all of them will be replaced.

### Fill in the rest

The raised letter has already made the string sort after `s`. So everything after it should be as small as possible. Go left to right and give each position the smallest letter that differs from the two before it.

<figure data-figure="ending"></figure>

This never gets stuck. At most two letters are ruled out, and `k` is at least 4. So no choice made here has to be taken back.

Resetting the ending to all `a` is not enough. On `abcabd`, the test `four-letters-carry`, that gives `abcada`, and `ada` is a palindrome. The answer is `abcadb`.

### When there is no answer

If every position fails, `s` is already the last beautiful string of its length. The picture below runs the same scan on `dcb`.

<figure data-figure="no-answer"></figure>

Return an empty string here, not `s` itself.

### Why it's correct

Look at where the answer first differs from `s`. That position must hold a later letter, and the letters before it are unchanged. The scan tries exactly those changes, and a position it passes has none that work.

Any string that first changes at an earlier position sorts later than ours. At the position we raise, we take the smallest letter that works. After it, each letter is the smallest that can go there. So nothing comes between `s` and our answer.

### Cost

At each position at most two letters are ruled out, so we try at most three before one fits or none is left. The scan visits each position at most once, and so does the filling. That is O(n) time, for any `k`. The letters are kept in a list we can change, so it takes O(n) space.
