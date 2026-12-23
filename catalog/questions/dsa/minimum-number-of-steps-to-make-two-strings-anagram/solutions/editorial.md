## Pair each letter of s with a letter of t

We may put the new letters anywhere, so there are many ways to change `t`. The answer is only a count: how many letters of `t` can stay as they are?

A letter of `t` can stay if it has a partner: an equal letter of `s` that no other letter of `t` is using. So we look for partners.

1. Take the letters of `s` one at a time.
2. Scan `t` for an equal letter that is still free, and mark it used.
3. Every letter of `t` left without a partner takes one step.

The picture below runs this on `s = "puppy"` and `t = "group"`. Watch the first `p` take the only `p` of `t`. The next two find none.

<figure data-figure="pair-off"></figure>

### Why it is correct

The words are equally long and partners come in pairs. So `t` has as many letters left over as `s` does. One step turns a leftover letter of `t` into a leftover letter of `s`, and after that both words match. Fewer steps can't work, since one step gives at most one more letter of `t` a partner.

### Cost

Each letter of `s` may scan all of `t`, so the time is O(n²). For 50,000 letters that is up to 2.5 billion comparisons, which is too slow. The used marks take O(n) space.

## Count letters and add up what t is short of

The scans only find out how many partners each letter has. Two counts tell us that: how often `s` uses the letter, and how often `t` does. The positions never matter.

So keep one number for each of the 26 letters, in a list called `need`.

1. For each letter of `s`, add one to its count.
2. For each letter of `t`, take one away.
3. Add up the counts that are above zero.

The picture below runs this on the same two words. Watch the count of `p`: `s` raises it to 3, and the one `p` of `t` brings it down to 2.

<figure data-figure="tally"></figure>

### Why it is correct

At the end, a count above zero is how many of that letter `t` is short of. A count below zero is how many it has to spare. Each step can fix one missing letter by changing a spare one, and there are enough spares because the words are equally long. So the answer is the number of missing letters.

Add only the counts above zero. Every step uses up one missing letter and one spare letter. Adding both sides would count each step twice, giving 6 here in place of 3.

### The trap: which letters, not how many

It is tempting to count only the letters of `t` that `s` doesn't use at all. The next picture tries that on `aabb` and `abbb`.

<figure data-figure="letter-set"></figure>

Every letter of `t` is in the set, so the shortcut says 0. But `t` has three `b`s and `s` has two, so one `b` must become an `a`. The counts show it: `a` ends at 1 and `b` at -1.

Comparing the words position by position fails too. `abcde` and `edcba` differ in four places, yet they are already anagrams.

### Cost

Each letter is read once, so the time is O(n). The list always has 26 counts, so the extra space is O(1). Keeping a count for each kind of item is called counting frequencies.
