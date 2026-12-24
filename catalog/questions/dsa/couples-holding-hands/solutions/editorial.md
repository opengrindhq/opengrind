## Search every arrangement

A swap can seat one couple and leave another apart. So it isn't clear which swap to make first, or how many we need.

The simplest way is to try them all. Start from the row we were given. Make every possible swap of two seats, and keep each new row that comes out. Then do the same from each of those rows. Rows are checked in order of how many swaps they took, so the first settled row gives the fewest. Searching level by level like this is called breadth-first search.

The picture below runs it on the small row `[1, 2, 0, 3]`. A row is settled when each pair on top has one colour.

<figure data-figure="rows-by-swaps"></figure>

It is correct, because every row with fewer swaps is checked first. But `n` couples can sit in `(2n)!` different rows. For 60 people that number has 82 digits.

From each row we make about `2n²` swaps, and each new row takes `2n` steps to copy. So the time is O((2n)! × n³) and the space is O((2n)! × n). We need to know which swap to make without trying the others.

## Settle one seat pair at a time

Take the first pair of seats and leave the person in its first seat where they are. Their partner has to sit beside them. If someone else is there, swap that person with the partner. Then move two seats on and do the same.

The partner is easy to name. People `2c` and `2c + 1` are a couple, so their numbers differ only in the last bit. That makes the partner of `p` equal to `p ^ 1`. A map from each person to their seat finds the partner in one lookup. After a swap, two people have moved, so two entries of the map change.

The picture below walks the third example. Watch the ring under the row. A plain line joins the two people of a couple. An arrow joins the two people who share a pair of seats. Follow lines and arrows in turn, going either way along an arrow, and you always come back to where you started: a loop.

<figure data-figure="seat-walk"></figure>

### Why it is the fewest

When every couple is settled, each couple is a small loop of its own. So the finished row has `n` loops, one for each couple.

A swap moves only two arrows, so it can cut one loop into two, but never into more. If the row starts with `L` loops, it needs at least `n - L` swaps.

Each of our swaps adds exactly one loop: it cuts the current couple off the loop it was in. So we make exactly `n - L` swaps, and nobody can do better. Always taking the next useful step, and never going back on it, is called a greedy algorithm.

A settled pair also stays settled. The partner is never to the left, because everyone there already sits with their own partner.

### The trap

It is tempting to count the couples who are apart. On `[1, 2, 0, 3]` that gives 2, but one swap settles both. The last swap in any loop of two or more couples settles two at once.

### Cost

The walk visits each of the `n` pairs once, and each visit takes constant work. Building the map is one more pass over the row, so the time is O(n). The map holds one seat for each person, so the space is O(n).
