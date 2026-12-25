## Try every arrangement and keep the palindromes

A few letters can be ordered in a huge number of ways, and almost none of them is a palindrome. How do we reach only the ones we want?

The simplest plan doesn't try. Build every ordering of the letters, and keep each one that reads the same backwards. Equal letters can swap places and spell the same word again, so keep the results in a set.

The picture below runs this on `aab`. Watch how many boxes on the right are crossed out.

<figure data-figure="every-ordering"></figure>

No ordering is skipped, so no palindrome is missed. But `n` letters have n × (n - 1) × … × 1 orderings, written n!. For 16 letters that is over 20 trillion, while at most 40,320 different palindromes can come out.

Checking one ordering takes O(n), so the time is O(n × n!). Besides the answer, the open calls hold up to `n` partly used strings, which is O(n²) space.

## Build the left half, then mirror it

We don't have to choose every letter. The picture below takes one palindrome and shows which letters were really a choice.

<figure data-figure="left-decides"></figure>

The right side is the left side reversed. A letter without a partner can only stand in the middle. So we need only build each different left side once.

### Which letters go left

Count each letter. Equal letters form pairs, and one of each pair goes to the left side. A letter with an odd count has one spare copy, which goes in the middle. The picture below shares out the letters of `abbcabb`.

<figure data-figure="share-out"></figure>

There is only one middle place. If two or more letters have a spare, no palindrome exists, and we return an empty list. That happens with `abc`.

<figure data-figure="two-spares"></figure>

### Build every left side

Fill the left side one letter at a time. Take a letter that still has a copy free, fill the rest, then put it back and try the next letter. This is called backtracking.

The picture below does this for `abbcabb`. Watch the free copies at the top. They say which lines can leave a box.

<figure data-figure="build-left"></figure>

### Why nothing is missed or repeated

Every palindrome of these letters has a left side made from exactly these copies. The search tries every free letter in every place, so it reaches that left side. Two paths first differ at a place where they took different letters. So their left sides differ, and so do their palindromes.

That works because we choose between different letters, not between copies. The next version treats the two `b`s as different. It takes the first one, then later the second one, in the same place.

<figure data-figure="each-copy"></figure>

Another slip is to leave out the middle letter. On `aab` that gives `aa`, but the answer is `aba`.

### Cost

Say there are `m` palindromes. Each takes at most n / 2 choices to reach and O(n) to write. Each choice looks through at most 26 letters, a fixed number. Counting the letters takes O(n), so the time is O(n + m × n).

Besides the answer, we keep the counts, the left side and at most n / 2 + 1 open calls. Each open call holds its list of letters to try, again at most 26. So the extra space is O(n).
