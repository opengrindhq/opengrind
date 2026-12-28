## Keep every string

Each word can go on the right or on the left. The obvious plan is to take the shorter join each time. But two joins can be equally long and still not be equally good.

The picture below tries that plan on `a`, `b`, `ab`. Watch which string it throws away.

<figure data-figure="one-string"></figure>

Both joins had two letters, but `ba` ends in the letter that `ab` starts with. That match only shows up one word later. So we can't choose yet.

We keep both strings instead. Each new word is then joined on both sides of every string we have. At the end we return the shortest length.

The picture below does this for `ab`, `a`, `ba`, `bc`. Watch the orange and blue strings in the last two steps.

<figure data-figure="every-string"></figure>

This is correct, because every choice of sides is tried. But each word doubles the strings. With `n` words and a total of `L` letters, that is O(2^n × L) time and space. It can't finish for 1,000 words.

## Best length for each pair of end letters

A new word only touches an end of the string. So a join depends on two letters of the string, its first and its last. The letters inside never matter again.

Take `ababa` and `aba` from the tree. Both start with `a` and end with `a`. Whatever words come next, the same choices drop the same letters from both. So `ababa` stays two letters longer, and we can forget it.

That leaves one length to keep for each pair of end letters. With 26 letters, there are at most 26 × 26 pairs. For the next word, take each pair and try both sides:

- **Word on the right.** The string keeps its first letter and takes the word's last letter. One letter goes if the string's last letter equals the word's first.
- **Word on the left.** The string takes the word's first letter and keeps its last letter. One letter goes if the word's last letter equals the string's first.

When two results land on the same pair, keep the smaller length. This is dynamic programming, and the state is the pair of end letters.

The picture below fills the boxes for the same four words. The purple box is the pair we extend. Blue is the word on the right, orange is the word on the left. It draws only the letters these words can put at the ends.

<figure data-figure="best-ends"></figure>

The tree ended with eight strings. Here the last word needs three boxes, and each one is extended twice.

### Why it's correct

Every string from the tree lands in the box for its end letters. A string is dropped only when another one has the same ends and is no longer. The one we keep can copy any later choice, and it ends no longer. So the shortest final length is never lost.

Two slips are easy to make:

- On the left, compare the word's last letter with the string's first. Comparing the two first letters returns 5 on the third example, but the answer is 4.
- Fill a fresh set of boxes for each word. Writing into the old ones lets a string skip a word, and `["mo", "om"]` returns 2 instead of 3.

### Cost

Each word looks at no more than 26 × 26 = 676 pairs and does constant work for each. That number never grows, so the time is O(n) for `n` words. At 1,000 words it is under a million steps. Only two sets of boxes are kept, so the space is O(1).
