## Check each pair against the earlier ones

The pairs of a string are easy to list: one starts at every position except the last. What's hard is that a pair can come back anywhere later, and it must count only once.

So we need to know, for each pair, whether it came before. The simplest way is to look back. Check the pair against the one at every earlier position, and stop at the first match. If nothing matches, the pair is new, so add 1 to the count.

The picture below walks the third example, `mississippi`. Each row of the grid is one pair, and each cell in it is one check.

<figure data-figure="look-back"></figure>

This is correct: a pair is counted at the first position it appears, and nowhere else. But a new pair is checked against every pair before it, so the rows get longer. In a string of 1,000 random letters that comes to about 320,000 checks. With 5,000 such strings it is over a billion, which is too slow.

For a string of n letters, this takes O(n²) time and O(1) extra space.

## Keep one copy of each pair

Looking back reads the same earlier pairs again and again, only to ask "have we had this one?" So remember the pairs instead of rereading them.

A **set** keeps one copy of each thing added to it. One that finds an item by its hash, a number worked out from the item, is called a hash set. For each string:

1. Start with an empty set.
2. Add the pair at every position but the last.
3. The size of the set is the answer for this string.

The picture below runs this on the same string. Watch the set: it grows when a pair is new, and stays the same when a pair comes back.

<figure data-figure="one-copy"></figure>

There were 10 positions and 7 different pairs. Three pairs came back, and the set didn't grow for them.

### Why it is correct

Every pair of the string goes into the set, so none is missed. A repeat adds nothing, so none is counted twice. What is left is one copy of each different pair.

A pair of equal letters is a pair like any other. In `zzzzzz` the pair `zz` starts at five positions, so the answer is 1. Skipping equal letters gives 0, and counting positions gives 5. The test `all-same-pair` catches both.

### Start again for each string

It is tempting to make one set and use it for the whole list. The picture below tries that on `aa`, `ab`, `ba`, `aa`.

<figure data-figure="kept-between"></figure>

The first string used up `aa`, so the last string got 0 instead of 1. Make the set inside the loop over the strings. The test `mixed-batch` catches this one.

### Cost

Each position is read once, and adding a pair takes constant time on average. That is O(n) time for a string of n letters, so the whole list takes time in proportion to its total length.

The set holds at most one entry for each position, which is O(n) space. With only lowercase letters it can never hold more than 26 × 26 = 676 pairs, however long the string is.
