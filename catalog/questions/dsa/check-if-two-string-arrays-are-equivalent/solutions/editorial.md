## Join both lists and compare

Both lists may give the same full text and still share no piece. In the first example, `pen` and `ci` face `p` and `enci`. So what do we compare?

The simplest way removes the cuts. Join the pieces of `word1` into one string, join the pieces of `word2` into another, and compare the two strings. The picture below does it on the first example.

<figure data-figure="join"></figure>

This is correct, because the question asks exactly whether those two strings are equal.

Let L be the number of letters in both lists together. Each letter is copied once and compared at most once, so the time is O(L). The two new strings hold every letter again, so the extra space is O(L) too.

### The trap: pairing up the pieces

It is tempting to skip the joining and compare piece 0 with piece 0, then piece 1 with piece 1. The picture below tries that on `["ab", "cd"]` and `["abc", "d"]`, the test `uneven-cuts`.

<figure data-figure="paired"></figure>

Counting the pieces first is wrong for the same reason. In the test `uneven-counts`, `["q", "rs"]` and `["qrs"]` give the same text with two pieces and one. A cut says nothing about the text.

## Compare letter by letter

To compare two strings, we only look at one letter of each at a time. The pieces already hold those letters in the right order. So the joined strings never have to be built.

Give each list its own position: which piece it is in, and which letter of that piece. The code calls these `i` and `a` for `word1`, and `j` and `b` for `word2`. Then repeat:

1. Compare the two letters. If they differ, return `false`.
2. Move both positions one letter forward.
3. If a piece has no letters left, go to the start of the next piece in that list.

The picture below runs this on the first example. Watch what happens at a cut: one marker changes piece, and the other just moves one letter.

<figure data-figure="letters"></figure>

Moving two positions along two sequences like this is called two pointers.

### Why it is correct

Both positions start at the first letter and move one letter at a time, skipping none. So the two letters compared always share a place in the full texts. If two of them differ, the texts differ, and no later letter can change that. The second example stops this way.

<figure data-figure="differ"></figure>

### The trap: one list ends first

The loop stops as soon as either list is used up. The other list may still have letters. In the test `prefix-only`, `["abc"]` faces `["abcd"]`: three letters match, and the `d` is never compared. So the last line returns `true` only if both lists are used up. The test `first-is-longer` checks the other direction.

### Cost

Each step reads one letter from each list, so the time is O(L), the same as before. The saving is space: four numbers in place of two new strings, which is O(1). It can also stop at the first difference, without reading the rest.
