## Stretches that become one number

Every merge removes one number, so we want as many merges as possible. The hard part is that one merge can spoil a later one.

The simplest plan takes the numbers from left to right and merges as soon as two neighbours match. The picture below tries it on the fourth example. Watch what happens to the three 1s.

<figure data-figure="from-the-left"></figure>

So the order matters. We could try every order, but in a long row of equal numbers each move has dozens of choices, and so does the next. That is hopeless for 150 numbers.

### Look at the last merge

Turn the question round. Which stretches, meaning runs of neighbours, can become one number? The picture below works back from the end of one that can.

<figure data-figure="last-merge"></figure>

A stretch can become one number only if some cut splits it into two parts that pass two tests:

- the two parts have equal sums;
- each part can become one number by itself.

It works the other way too. If both tests pass, turn each part into one number, then merge the two. A single number passes from the start.

### Fill in the table

Both parts are shorter than the stretch. So work out the short stretches first, and keep each answer in a table. Working out ranges from shorter ranges is called interval dynamic programming.

The picture below fills the table. Watch the boxes where the sums match but the answer is still red.

<figure data-figure="stretches"></figure>

A running total, `prefix`, gives the sum of any stretch with one subtraction. All values are positive, so moving the cut to the right makes the left sum larger and the right sum smaller. At most one cut can balance them, and the search stops there.

### Cut the array into the fewest pieces

Each number left at the end came from one stretch, and those stretches cover the array in order. So the answer is the fewest green stretches that cover it. We call the chosen stretches pieces.

Let `best[end]` be the fewest pieces for the first `end` numbers. Try every green stretch that could be the last piece, and add one to the best answer for what comes before it.

<figure data-figure="pieces"></figure>

### Why nothing is missed

The table asks about every stretch and every cut, so it finds every stretch that can become one number. The second pass tries every possible last piece. In a cut with the fewest pieces, no two neighbours are equal: they could merge, and that would leave one piece fewer. So the moves really do stop there.

Don't skip the second test. On `values = [3, 1, 1, 1, 2]` the whole array cuts into two parts that both add up to 4. Checking only the sums would return 1, but the answer is 3.

### Cost

There are about n²/2 stretches, and each tries up to n cuts. That is O(n³) time, about 560,000 cuts for 150 numbers. The second pass takes O(n²). The table takes O(n²) space.
