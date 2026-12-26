## Find the letter, then reverse the front

Reversing letters is the easy part. The hard part is knowing how many to reverse, because `ch` can appear once, several times, or never.

One position settles it: the first place that holds `ch`. Everything up to it reverses, `ch` included. Everything after it stays. So the work splits into two small jobs: find that position, then reverse the front.

### Find where the front ends

Read the word from the left and stop at the first `ch`. Going from the left matters, because the first one we meet is the first one in the word.

The picture below does this for `candlelit` with `ch = l`. The blue part grows by one letter at a time. Watch it stop at the first `l`, before the walk ever sees the other one.

<figure data-figure="find-end"></figure>

If the walk reaches the end without a match, there is no front to reverse. The answer is the word as it was given. The picture below shows that case on `zoo` with `ch = x`.

<figure data-figure="no-match"></figure>

This is why `end` starts at -1. No letter has that position, so it can only mean "not found". When `end` is still -1 after the walk, the code returns the word at once.

### Reverse the front

The first letter of the front belongs where the last one is, and the last belongs where the first is. One swap finishes both. The same holds for the pair just inside them.

So put `left` on place 0 and `right` on the first `ch`. Swap the two letters, move both positions one place inward, and stop when they meet or cross. Moving two positions toward each other like this is called two pointers.

<figure data-figure="swap-front"></figure>

### Why it is correct

`left` and `right` are always equally far from the two ends of the front. So the letters they mark need each other's places. If one letter is left in the middle, it is already in place.

`right` starts on the first `ch` and only moves left. So no letter after that `ch` is ever touched.

### Two traps

The first is searching from the wrong end. That finds the last `ch`, and too many letters reverse. On `repeated-letter`, `banana` with `ch = a`, the whole word reverses to `ananab`. The right answer is `abnana`.

The second is stopping one place early. Then `ch` stays where it was. On `two-letter-end`, `ab` with `ch = b`, that returns `ab`. The right answer is `ba`.

### Cost

For a word of `n` letters, the search reads each letter at most once, and each letter is swapped at most once. Copying the letters out and joining them back takes one more pass each. So the time is O(n).

The copy of the letters takes O(n) space. Many languages need it, because their strings can't be changed in place.
