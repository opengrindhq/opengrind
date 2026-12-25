## Track the letters that lack a partner

You may put the letters in any order, so there are far too many orders to try. Even the 7 letters of `carrace` can be arranged in 630 different ways, and `s` can hold 5,000 letters.

So don't build the palindrome. Ask what a finished one needs from its letters. The picture below shows one made from `carrace`.

<figure data-figure="partners"></figure>

Each letter faces an equal letter in the mirrored place. Only the middle place faces itself. So the letters must form pairs, with at most one letter left over.

That turns the question into a count: how many letters have no partner? The order of `s` no longer matters.

To count them, read the letters once and keep a set of the ones still waiting for a partner. A set holds each letter at most once and can tell quickly whether a letter is in it.

- If the letter is already in the set, the two copies are partners. Remove it.
- If it isn't, add it. It waits for the next copy.

The picture below runs this on `carrace`. Watch the set grow to three letters, then shrink as each one finds its partner.

<figure data-figure="pair-off"></figure>

One letter is left at the end, and it takes the middle. The answer is `true`.

A pair on its own doesn't settle the question. The next picture runs the same code on `aabc`, where `a` pairs off but `b` and `c` don't.

<figure data-figure="two-left"></figure>

### Why it is correct

A letter is in the set exactly when we have read an odd number of its copies. So the set ends with one entry for each letter whose count is odd.

If two or more letters are left, no order works. Each needs a place without a mirrored partner, and a palindrome has at most one. If one or none is left, we can build a palindrome. Put one copy of each pair on the left, its partner in the mirrored place on the right, and the leftover letter in the middle.

### Mistakes that look right

- **Asking for exactly one letter left.** In `aabb` every letter has a partner, so the set ends empty. `abba` is a palindrome, so the test must be "at most one".
- **Answering `true` at the first repeat.** On `aabc` this stops at the second `a` and never sees that `b` and `c` are both alone. It also answers `false` for an empty string, which is a palindrome.

### Cost

Each letter is read once, and looking in the set, adding and removing take constant time on average. That is O(n) time. The set never holds more than the 26 lowercase letters, however long `s` is, so it takes O(1) extra space.
