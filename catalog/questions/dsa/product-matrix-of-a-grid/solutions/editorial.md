## Multiply the other cells for each cell

Every answer leaves out one cell, and a different one each time. The products are also enormous: 100,000 values of up to a billion each.

Size is the easier problem. We only want the remainder modulo 12345, and we may take it after every multiplication. Dropping a multiple of 12345 along the way never changes the final remainder. So no number we keep is ever larger than 12344.

The grid's shape doesn't matter to a product. So read it row by row into one line, `flat`. The cell in row r, column c sits at position `k = r * m + c`. Going back, `r = k // m` and `c = k % m`.

Now take each position in turn and multiply all the others. The picture below does this on the fourth example.

<figure data-figure="every-other"></figure>

It is correct, but slow. A grid of N = n × m cells takes about N² multiplications. That is 10 billion for 100,000 cells, so O((n × m)²) time. The line takes O(n × m) space.

## Prefix and suffix products

The tempting shortcut is one total: multiply everything once, then divide each cell back out. The picture below tries it. Watch the total when 823 comes in.

<figure data-figure="one-total"></figure>

The trouble is that 12345 is not prime: it is 3 × 5 × 823. Once a 3, a 5 and an 823 are in the total, the remainder is 0. No division brings the answers back from 0.

Modular division has a second limit. It works only for values that share no factor with 12345, so you can't divide by 3, 6 or 10 at all.

So never put the cell in. Leaving out one position splits the line into two pieces: the values before it and the values after it. The answer is one piece's product times the other's.

Neighbouring positions share almost all of each piece, so the pieces are cheap to build. The product of the first five values is the product of the first four, times one more. One walk from the front fills an array called `prefix`, where `prefix[k]` is the product of the k values before position k.

<figure data-figure="from-front"></figure>

A second walk, from the back, fills `suffix`. There `suffix[k]` is the product of the values from position k to the end.

<figure data-figure="from-back"></figure>

Then `answer[r][c] = prefix[k] * suffix[k + 1] % 12345`. In the picture below, the cells before the crossed-out one are blue and the cells after it are orange. Each group's product is waiting in the box of the same colour.

<figure data-figure="join"></figure>

### Why it is right

`prefix[k]` stops just before position k, and `suffix[k + 1]` starts just after it. Together they hold every value once, except the cell's own. The first and last cells have nothing on one side. There the box holds 1, the product of no values.

The `+ 1` matters. `suffix[k]` includes the cell's own value, so `prefix[k] * suffix[k]` is the product of the whole grid for every cell. On the first example, `[[2, 5, 3]]`, that gives 30 three times instead of 15, 6 and 10.

A 0 needs no special case. It means only that this piece's product is a multiple of 12345. An answer comes out 0 only when the other cells really do multiply to a multiple of 12345.

### Cost

Reading the grid, two walks and the join each touch every cell once: O(n × m) time. The line and the two arrays take O(n × m) space.
