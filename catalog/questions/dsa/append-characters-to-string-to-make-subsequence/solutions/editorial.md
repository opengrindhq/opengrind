## Try each prefix of t

Some letters of `t` are already in `s`, but they only help if they come in the right order. We need to know how much of `t` we can keep.

Added letters go after all of `s`. So `s` must hold the front of `t`, called a prefix, and the added letters are the rest. The longest prefix that fits leaves the fewest letters to add.

The simple way is to try all of `t`, then one letter less each time. Each check reads `s` from its front and looks for the letters of the prefix in order. The picture below does this for `s = "mango"` and `t = "gym"`.

<figure data-figure="prefixes"></figure>

The answer is right, because every longer prefix has failed. If no letter of `t` fits, the empty prefix always does, and all of `t` is added.

The slow part is reading `s` again for every prefix. Write `n` for the length of `s` and `m` for the length of `t`. There can be `m` checks. Each copies up to `m` letters for the prefix and reads up to `n` letters of `s`. That is O(m × (n + m)) time. At 100,000 letters each, that is about 10 billion reads. Only one prefix is kept at a time, so it takes O(m) space.

## Match t against s in one pass

All those checks begin with the same matches. A longer prefix only asks for more letters after them. So one walk over `s` can find the longest prefix by itself.

Keep `matched`, the number of letters of `t` matched so far. Then `t[matched]` is the one letter needed next. If the letter of `s` is the one needed, match it and add 1 to `matched`. Otherwise pass over it.

The picture below runs this on `s = "abcab"` and `t = "bcx"`. Watch the first `b`: a second one comes later in `s`.

<figure data-figure="walk"></figure>

After the walk, the letters of `t` that are not matched must be added. That is the length of `t` minus `matched`. On `s = "xyzabc"` and `t = "abc"`, everything is matched and the answer is 0.

### Why the first match is safe

Suppose some way of matching uses a later copy of a letter. Move that letter back to its first match. It still comes before the next letter, so the matching still works. So no other choice can match a longer prefix.

One position in each string, both moving only forward, is called two pointers.

### The traps

Checking only that a letter appears in `s` ignores the order. On `s = "ab"` and `t = "ba"`, both letters appear, but no `a` comes after the `b`. The answer is 1, not 0.

Matching from the back starts at the wrong end of `t`. The picture below does this on `s = "abcab"` and `t = "bcx"` and says 3. The answer is 1.

<figure data-figure="from-back"></figure>

Check that `matched` is still inside `t` before reading `t[matched]`. All of `t` may be matched while `s` still has letters left.

### Cost

Each letter of `s` is read once, with at most one comparison. That is O(n) time. Only one count is stored, so it is O(1) space.
