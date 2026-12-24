## Sort both strings and find the first difference

Every letter of `t` but one has a partner in `s`. The letters of `t` come in any order, so a letter and its partner can sit far apart.

One tempting shortcut is to return the first letter of `t` that `s` doesn't contain. That fails when the added letter repeats one of `s`. For `s = "ab"` and `t = "aab"`, nothing in `t` is new. The test `added-repeat` catches it.

Sorting puts partners side by side and keeps every copy. The sorted `t` is the sorted `s` with one letter slipped in, so walk both together and stop at the first difference. The picture below does this for `s = "bca"` and `t = "abcb"`. Watch the green run, then the first position that breaks it.

<figure data-figure="sorted-middle"></figure>

Why is the letter of `t` there the added one? Everything before it is paired. Both copies are in order, so the letters `s` has left all sort after this one. It has no partner, so it must be the added letter.

Sometimes no position differs. The next picture shows `s = "abc"` and `t = "dabc"`, where the added letter sorts after all the others.

<figure data-figure="sorted-end"></figure>

So the code needs a line after the loop: return the last letter of the sorted `t`. Leave it out and `added-largest` returns nothing.

Sorting takes O(n log n) time and the walk O(n). The two sorted copies take O(n) space.

## Cancel every pair with XOR

We sorted only to bring partners together. Can partners remove each other wherever they sit?

A letter is stored as a number, its code: `b` is 98. In binary, that number is a row of bits. Let a letter flip some bits of a running number, `result`: the ones where its code has a one. Fold in the same letter again, and it flips the same bits back. This operation is exclusive-or, or XOR, written `^`.

So start `result` at 0 and fold in every letter of `s`, then every letter of `t`. The picture below does this for `s = "bca"` and `t = "abcb"` again. Each row is one letter. Under them, `result` shows its bits after each step. Watch what happens when a letter's partner arrives.

<figure data-figure="flip-bits"></figure>

### Why it is correct

Look at one bit of `result`. It ends as a one only if it was flipped an odd number of times. A letter of `s` and its partner in `t` flip it twice or not at all, so together they change nothing. Only the added letter has no partner. Its flips were made on zeros, so `result` ends as its code. Turn that code back into a letter and return it.

A repeated letter needs no special care. In the picture, `b` is read three times. Two copies undo each other and one is left. It doesn't matter which of the two in `t` we call the added one.

An empty `s` works too: `t` is one letter, and `result` is its code.

### Two slips

Start `result` at 0. Any other number has no partner to undo it, so its bits stay mixed into the answer.

Return the letter, not `result` itself. The question asks for `b`, not 98.

### Cost

Each letter is read once, with constant work, so this is O(n) time. Only one number is kept, so it is O(1) space.

Two other ways are just as fast. Add up the codes of `t`, take away the codes of `s`, and the added letter's code is left. Or keep a count for each of the 26 letters, up for `s` and down for `t`, and find the one below zero.
