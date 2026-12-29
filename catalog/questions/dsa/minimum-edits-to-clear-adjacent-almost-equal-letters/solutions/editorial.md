## Table of the last letter

A change can pick any of 26 letters, and the pick must suit the letters on both sides. So it isn't clear which letter to choose before seeing the rest of the word.

The careful way is to keep every choice open. Go through the word one position at a time. For each of the 26 letters, record the fewest changes so far if this position ends as that letter.

To fill a cell, look at the row above. Leave out the letters that clash with this one, and take the cheapest of the rest. Then add 1 if this letter is not the word's own. Reusing the row above like this is called dynamic programming.

The picture below fills the rows for the first example. Watch the green cell in each row, the one that keeps the word's own letter. The red cells above it are the ones it may not follow.

<figure data-figure="letter-table"></figure>

The answer is the cheapest cell of the last row. No choice is skipped, so it is correct.

Each position tries 26 letters against 26 letters before it. That is O(26² · n) time, about 67,000 checks for 100 letters, and O(26) space for one row. It passes. But look at how little the table says: which new letter we pick hardly ever matters.

## Scan left to right and skip past each change

Why doesn't the pick matter? In the first example, `y` clashes on both sides. The picture below replaces it and crosses out every letter its neighbors forbid.

<figure data-figure="one-change"></figure>

A neighbor forbids at most three letters, so two neighbors forbid at most six. At least 20 of the 26 always remain. So one change can fix the pair on its left and the pair on its right, and we never need to say which letter we used.

That gives the plan. Check the pairs from left to right. When two letters clash, one of them has to change. Everything to the left is already settled, so changing the left letter helps no other pair. Change the right one, because it is also in the next pair. That pair is now fixed, so skip it.

The picture below runs this on the first example. Watch the crossed pair: the scan never checks it.

<figure data-figure="scan"></figure>

Taking the best step at each clash and never going back is a greedy scan.

### Why it is the fewest

Each counted clash is a pair of the word's own letters that must change. After counting one, the scan moves past both of its letters. So no two counted pairs share a letter, and no single change can fix two of them. Any plan needs at least one change for each counted pair, and the scan makes exactly that many.

### The near miss

Moving one place after a change, not two, counts every clashing pair. On `aaa` that gives 2, but changing the middle letter is enough.

<figure data-figure="every-clash"></figure>

### Cost

The scan checks each pair at most once, so it takes O(n) time. It stores a position and a count, so O(1) space.
