## Compare each letter with the next one

Every letter has a fixed value, but a letter doesn't always add to the number. In XVI the X adds 10. In XLII the same X takes 10 away.

The simplest idea is to ignore that and add every letter. The picture below tries it on `s = "XLII"`, which should give 42. Watch the second step.

<figure data-figure="add-all"></figure>

The total comes to 62, which is 20 too many. The X should have taken 10 away, and we added 10 instead. So the only question for each letter is whether to add it or take it away.

The six special pairs answer it. In every one, the smaller letter stands right before a larger one. Everywhere else in a valid numeral, the next letter is the same size or smaller. **So a letter is taken away exactly when the next letter is larger.**

Walk from left to right, looking one letter ahead. If the next letter is larger, subtract this one. Otherwise add it. The last letter has no next one, so the code uses 0 for the value after it, and it is always added.

The picture below runs this on the same numeral. Watch the row "counts as": only the X turns negative.

<figure data-figure="look-ahead"></figure>

### Why it's correct

A pair such as XL is worth 50 - 10. Taking 10 away at the X and adding 50 at the L gives the same amount. So the pair needs no code of its own, and no letter has to be skipped. Every other letter is added, as the rules say.

The comparison also covers all six pairs at once. A near-miss is to subtract only the letter I, since IV and IX are the pairs people remember. On `s = "CXC"` that returns 210. The X before the last C should be taken away too, and the answer is 190.

Equal letters matter as well. In II the next letter is the same size, not larger, so both are added. Writing `<=` in place of `<` would take the first one away.

### Cost

Each letter is read once, with one look at the letter after it. That is O(n) time for `n` letters. The table of values always has seven entries, and the rest is a few numbers, so it is O(1) space.
