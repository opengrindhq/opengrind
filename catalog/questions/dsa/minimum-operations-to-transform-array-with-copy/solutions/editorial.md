## Copy each entry in turn and add up every gap

`b` has one value more than `a`, so exactly one entry of `a` gets copied. The hard part is choosing which one, and which value of `b` each entry should become.

Start with the copied entry. It has to become two values. Copying it at once makes both of them walk the same stretch. The picture below shows an entry at 2 that must become 6 and 8. It is cheaper to walk first, copy at the nearer value, and send one on.

<figure data-figure="shared-walk"></figure>

So the copied entry costs its **spread**: the highest of the entry and its two values, minus the lowest. If the entry lies between its two values, one goes down and one goes up, and the total is the same spread.

Next, who becomes what? The picture below pairs the same numbers in two ways. When two lines cross, the two walks meet at some value on the way. There the entries can trade values for free, so uncrossing never adds a step.

<figure data-figure="untangle"></figure>

Uncross everything and one pairing is left. Put both lists in order. The entries before the copied one take the lowest values of `b`, one each. The copied entry takes the next two, and the rest take what remains. So choosing the entry settles everything else.

That leaves one choice for each entry, so try them all. The picture below does this on the fourth example. Blue columns come before the copied entry and orange columns after it. Each costs the gap between its two numbers.

<figure data-figure="each-source"></figure>

The lowest total is 5. The copy itself is one more step, so the answer is 6.

Lining up `n + 1` places for each of `n` entries is O(n²) time, with O(n) space for the longer list. With 100,000 entries that is about 10 billion gaps, which is too slow.

## Sort, then try each source with its two neighbours in b

Look at the rows of that table again. When the copied entry moves one place on, the blue side gains one pair and the orange side loses one. All the other gaps are the same as before, yet we added them up again.

So add them once. An entry before the copied one always pairs with the value at its own place. An entry after it always pairs one place further on. The picture below keeps a running total of each kind. Blue builds from the top of the table, orange from the bottom.

<figure data-figure="running-sums"></figure>

Running totals like these are called **prefix sums** and **suffix sums**. With both ready, a row needs one new number, the spread. The picture below fills the last two columns.

<figure data-figure="look-up"></figure>

### Why nothing is missed

Any plan copies one entry, and every entry gets a row. Within a row, uncrossing shows that no other pairing is cheaper, and no walk can be shorter than the spread. So the lowest total is the true minimum.

Two mistakes come close. Always copying the largest entry returns 9 on `a = [1, 10]`, `b = [1, 2, 10]`, where the answer is 2. Charging the copied entry two separate gaps returns 7 on the fourth example instead of 6.

### Cost

Sorting takes O(n log n) time. The three passes after it are O(n), so sorting decides the total. The two lists of sums take O(n) space. The total can pass 100 billion, so C++ and Java need a 64-bit integer for it.
