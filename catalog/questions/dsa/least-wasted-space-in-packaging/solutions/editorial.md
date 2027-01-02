## Find a box for each package alone

With one supplier, the choice is easy. Each size comes in any number, so packages never compete for a box. Each one takes the smallest box that holds it. The hard part is doing this fast, for every supplier.

Start with the direct way. For each supplier and each package, look through all the supplier's boxes. Keep the smallest one that holds the package, and add the space left over. If a package fits in no box, the supplier is out.

The picture below runs this on the fourth example. Watch the grid: each step fills in one wasted amount.

<figure data-figure="one-by-one"></figure>

This is correct, but every package looks at every box. With 100,000 packages and 100,000 boxes, that is 10 billion looks. It takes O(n × S) time, where S is the total number of boxes. It needs O(1) extra space.

## Give each package the smallest box that fits

Look at which packages end up in the same size of box. The picture below colours them, first in the order given, then from smallest to largest.

<figure data-figure="side-by-side"></figure>

In order of size, packages that share a box size sit side by side. So we can add up the waste of a whole block at once, instead of one package at a time.

Take a box size and the block of packages that use it. Their boxes have `box × count` of room. The packages fill part of it, and the rest is waste. So two questions remain for each box size:

- **Where does the block end?** At the last package that is no larger than the box. The packages are sorted, so a binary search finds it. The block starts where the one before it ended.
- **How much do its packages fill?** Keep running totals of the sorted sizes, called prefix sums. The total up to the end of the block, minus the total up to its start, is what they fill.

The picture below shows this. The first step is the supplier with only one box size. The next three are the supplier with sizes 6, 9 and 12. The supplier with sizes 8 and 4 has no steps here; the next picture shows why.

<figure data-figure="blocks-run"></figure>

The two totals, 19 and 5, are the same as before, with one step per box size instead of one per package.

### Check the supplier first

A package larger than every box belongs to no block. The sums above would leave it out without a word, and the supplier's total would look too good. So check first that the supplier's largest box holds the largest package. If it does, every package fits.

<figure data-figure="pick-supplier"></figure>

On `packages = [4, 6, 7]` with suppliers `[1, 5]` and `[4, 6]`, skipping this check gives 0. The right answer is -1, because nobody sells a box for the 7.

### Why nothing is missed

Every package is in exactly one block: the one for the smallest box that holds it. No choice of boxes from that supplier can waste less. Every supplier that can hold all the packages is measured, so the least total is the answer.

One trap is left. A total can reach almost 10 billion, and the modulo can turn a large total into a small number. So compare the full totals, and take the modulo once, at the end.

### Cost

Sorting the packages takes O(n log n) time. Sorting every supplier's sizes takes at most O(S log S). Each box size then needs one binary search, O(S log n) in all. The sorted packages and running totals take O(n) space. A sorted copy of one supplier's sizes takes O(k), where k is the longest list.
