## Mark the wrong cells for every pair

We know where the letter goes. What we don't know is which value it should hold, and which value the background should hold.

Suppose someone picks both values for us. Then every cell has one value it must hold. A cell that holds something else needs one change, and a cell that is already right needs none. So the cells to change are fixed, and we only have to count them.

There are three values, so the letter has three choices and the background has two left. That makes six pairs. The simplest way is to go through the whole grid for each pair and list the cells that are wrong.

The picture below does this on the third example. Watch the crossed cells: they change from pair to pair, though the grid never does.

<figure data-figure="mark-wrong-cells"></figure>

It is correct, because all six allowed pairs are tried. Each pair reads all `n × n` cells, and six is a fixed number, so this takes O(n²) time. The code also keeps the list of wrong cells and a grid that says which cells are on the letter, so it takes O(n²) space.

But the same cells are read six times. With more possible values there would be many more pairs, and each would read the whole grid again.

## Count values on and off the letter, then try pairs

Look at what one pair needs from the grid. To make the letter all 1, we change the letter cells that don't hold 1. It doesn't matter where they are, only how many there are.

So read the grid once. Count how many letter cells hold each value, and how many background cells do. The picture below fills in those six counts, a row at a time.

<figure data-figure="count-once"></figure>

Now a pair needs only two of the counts. The letter's changes are its size minus the count of its chosen value. The background's changes work the same way. Add the two numbers.

The picture below works out every pair from the counts. These are the same numbers as before, and the grid isn't read again.

<figure data-figure="price-pairs"></figure>

The best pair puts 1 on the letter and 2 on the background. It takes 2 + 11 = 13 changes.

### Why it's correct

One change fixes exactly one cell, so a group can't reach its value with fewer changes than it has wrong cells. The two groups share no cell, so their changes add up. Every finished grid uses one of the six pairs, and we try them all.

It is tempting to give each group its own most common value and stop. In the third example that is 1 for both groups. It would take only 12 changes, but the grid would be all 1s, with no letter on it. The test `all-ones-three-by-three` shows it best: this mistake returns 0, and the answer is 4.

The centre cell needs care too. Both arms and the stem reach it, but it is one cell. One yes-or-no test for each cell, "is it on the letter?", counts it once.

### Cost

One pass reads `n × n` cells, which is O(n²) time. Trying the six pairs is constant work. We store six counts, so the extra space is O(1).
