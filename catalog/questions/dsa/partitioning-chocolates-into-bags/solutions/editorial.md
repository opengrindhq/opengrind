## List every packing

The bags look the same, and that is what makes the counting hard. If we name the bags and try all of them for each chocolate, we count one packing again for every order of its bags.

So don't name them. Add the chocolates one at a time, in order of their labels. The next chocolate has two choices: join a bag that is already open, or open a new one. A bag is then known by the first chocolate in it, so its place never matters.

Some packings can be dropped early. If the chocolates still to come are too few to open the missing bags, joining a bag leads nowhere.

Step through the picture, which packs 4 chocolates into 3 bags. Purple is the packing being grown. Blue rows are new packings where the chocolate joined a bag. An orange row is one where it opened its own.

<figure data-figure="every-packing"></figure>

This is correct. Take the newest chocolate back out of any packing, and exactly one smaller packing is left. So each packing is made once.

But the list gets huge. Ten chocolates in 5 bags already make 42,525 packings. Each chocolate has up to `k` choices, and each new packing is copied, so this takes O(n · k^n) time and space.

## Table over chocolates and bags

Look at the last chocolate in every finished packing. It is either alone or it shares a bag. The picture below sorts the 6 packings that way and then takes chocolate 4 out.

<figure data-figure="last-chocolate"></figure>

- **Alone.** Its bag goes with it. What is left is a packing of the other chocolates in one bag fewer, and each of those comes up once.
- **Sharing.** The same number of bags is left. Each smaller packing comes up once for every bag the chocolate could have been in.

So we don't need the packings themselves, only how many there are. Let `ways(i, j)` be the number of packings of `i` chocolates in `j` bags:

`ways(i, j) = j × ways(i - 1, j) + ways(i - 1, j - 1)`

These counts have a name: Stirling numbers of the second kind.

Both counts on the right have one chocolate fewer. So fill a table one row at a time, starting from no chocolates. No chocolates in no bags is one way. Building each answer from smaller answers like this is called dynamic programming.

Step through the picture. The box straight above, in blue, is multiplied by the number of bags. The orange box to its left is added as it is.

<figure data-figure="counts"></figure>

Each row reads only the row above it. That is why older rows are crossed out, and why the code keeps just two: `prev` and `cur`.

### Why it's correct

The last chocolate is alone or it isn't, so every packing is in exactly one case. The row above is final before we read it, so each new row is final too.

The near-miss is to forget the `j ×` and add the two boxes as they are. For 4 chocolates in 2 bags that gives 3, but the answer is 2 × 3 + 1 = 7. A chocolate that joins has a choice of bags, and each choice is a different packing.

### Keep the numbers small

The counts grow fast, so take the remainder at every box, not only at the end. It doesn't change the final remainder. One product can still reach about `10^12`. That needs a 64-bit integer in C++ and Java, and JavaScript's ordinary numbers hold it exactly.

### Cost

There are `n` rows of at most `k` boxes, and each box takes constant work, so this is O(n · k) time. At the largest input that is about half a million boxes. Two rows of `k + 1` counts take O(k) space.
