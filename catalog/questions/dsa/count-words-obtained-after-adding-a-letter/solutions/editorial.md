## Sort the letters and drop one

A target word doesn't show which letter was added, or which start word it came from. The letters may be in any order too. So there seem to be many things to try.

Trying to build targets is a lot of work. Each start word could take any of its missing letters. There can be 50,000 start words, and we would compare every new word with every target.

Going backwards is easier. If a target came from a start word, taking the added letter away leaves that start word's letters. A target has at most 26 letters, so there are at most 26 letters to take away.

The order still gets in the way. Drop `b` from `bdca` and we have `dca`, but a start word might be spelled `cad`. So we sort the letters of both. No letter repeats, so two words have the same letters exactly when their sorted letters match.

Keep every start word, sorted, in a hash set. A hash set can say whether it holds something without looking through all its items. The picture below takes each target of the last example and drops one letter at a time. Watch `abc`: it stops at its second letter, before `c` is tried.

<figure data-figure="drop-letters"></figure>

### Cost

Take `t` targets of length `L`. Each has `L` letters to drop, and each drop sorts what is left. That is O(t × L² log L) time, plus sorting the start words once. The set holds `s` start words, which takes O(s × L) space.

With 50,000 targets of 26 letters, that is over a million small sorts. The sorting is the part to remove.

## Bitmask lookup

Sorting only serves to forget the order. We can store each word in a form that never had an order.

Give each letter its own value, twice the one before it: `a` is 1, `b` is 2, `c` is 4, up to `z`. A word's number is the sum of its letters' values. Each value is larger than all the smaller ones together, so no two sets of letters share a sum.

The picture below turns the start words into numbers. In binary, each letter is one digit: 1 if the word has it, 0 if not. A number used like this, as a row of yes-or-no marks, is called a bitmask.

<figure data-figure="word-numbers"></figure>

Now dropping a letter takes a single step: subtract its value. Nothing is copied and nothing is sorted. The code writes it as `mask ^ bit`, which flips that one digit from 1 to 0.

The picture below makes the same nine drops as before, in the same order. Only the form of what is left has changed.

<figure data-figure="subtract-letters"></figure>

### Why nothing is missed

Suppose a target can be made. Then one of its letters is the added one. We try each letter until one works, so we either reach that one or have already counted the target. When a lookup finds a start word, adding the dropped letter back gives the target. That letter is new to the start word, because a target never repeats a letter.

Stop at the first hit. `abc` comes from `ba` by adding `c`, and from `ac` by adding `b`. On `two-starts-one-target`, code that carries on after a hit returns 2, but the answer is 1.

### Cost

Making a word's number reads each of its letters once. A target then needs at most one subtraction and one lookup for each letter. So the time is O(n), where `n` is the total length of all the words. The set holds one number for each start word, which is O(s) space.
