## Try every cut with a table

It's easy to check one piece for a repeated letter. The hard part is choosing where to cut, because each cut changes what the later pieces must hold.

So try them all. Every plan ends with some last piece, and the letters before that piece are a shorter version of the same question. Let `best[i]` be the fewest pieces for the first `i` letters. To fill it, try every start `j` for the last piece. If the letters from `j` up to the end hold no repeat, that plan costs `best[j] + 1`. Keep the smallest.

The picture below fills these counts for the fourth example. The grid under them holds every piece of the string. Each step checks one column of it: the pieces that end at the newest letter.

<figure data-figure="every-cut"></figure>

This is correct, because no last piece is skipped. Filling a table from answers to shorter versions like this is called dynamic programming.

It is slow, though. A string of `n` letters has about `n²/2` pieces, and checking one reads all its letters. That is O(n³) time. The table takes O(n) space. With 100,000 letters there are about 5 billion pieces.

Look at the green pieces again. The last piece used was always the longest one with no repeat. We may not need to try the others.

## Cut when a letter repeats

Take any plan that follows the rule. Slide its first cut to the right, one letter at a time, until the next letter would be a repeat. The first piece grows, still with no repeat. The second piece only loses letters, so it can't gain one. If it loses all its letters, the plan has one piece fewer. Then do the same for the next cut.

The picture below does this to a plan that cuts early.

<figure data-figure="slide"></figure>

Sliding a cut never adds a piece. So any best plan can be turned into the one where every piece runs as long as it can, with no more pieces than before. That plan is the only one we need.

Building it takes one walk. Keep the letters of the current piece in a set. If the next letter is not in the set, the piece takes it in. If it is, the piece ends, and that letter opens the next one. Taking the best step at each point and never going back is called a greedy method.

The picture below walks the same string over the same grid. Watch the set: a cut comes when it already has the letter being read.

<figure data-figure="walk"></figure>

### The letter that repeats

The letter that forces the cut belongs to the new piece. So the new set starts with that letter, not empty. On `s = "xxx"`, starting with an empty set forgets the second `x`. The third `x` then looks new, and the count is 2 instead of 3.

The count starts at 1, not 0, because the first piece is open before any cut.

### Cost

Each letter is looked up once and added once, so the walk is O(n) time. A new set starts empty, and clearing one takes at most 26 steps. The set never holds more than 26 letters, so the space is O(1).
