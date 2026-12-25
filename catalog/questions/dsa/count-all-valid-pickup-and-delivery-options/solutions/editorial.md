## Build every valid sequence

Each order adds a rule: its pickup comes before its delivery. Orders can overlap in any way, so the valid lists are hard to count by eye.

The simplest way is to build them all, one order at a time. Take every list we have so far. The next order makes it two events longer, so pick two places in the longer list. The earlier one gets the pickup and the later one the delivery. The old events fill the other places, in the order they had.

The picture below does this for two orders. The grid has a cell for every pair of places. In the dotted cells the delivery is not after the pickup, so they are ruled out. Watch each blank cell turn into one list.

<figure data-figure="every-list"></figure>

This is correct. Take the last order out of any valid list, and one valid list for the other orders is left. So every list is built, and built once.

But the lists pile up. Five orders already have 113,400 of them, and ten have more than 2 quadrillion. Building them takes O(n · (2n)! / 2^n) time and space, since each list holds `2n` events.

## Add one order at a time and multiply

We only need how many lists there are, not the lists. Look at what decided the six new lists: the pairs of places. The names already in the list never mattered, only its length.

So every list for `i - 1` orders grows into the same number of lists for `i` orders. We can count the pairs of places once and multiply.

With order `i` the list has `2i` places. The pickup can take any of them, and the delivery any of the other `2i - 1`. Exactly half of those picks have the pickup first. That leaves `2i × (2i - 1) / 2` pairs.

The picture below counts four orders. The blue cells are the pairs the new order can take. Watch the triangle grow by two columns, and the count above it multiply by its size.

<figure data-figure="multiply"></figure>

### Why it's correct

A list for `i` orders is one shorter list plus one pair of places. Different choices give different lists, because taking order `i` out gives both back. So multiplying counts each list exactly once.

### Keep the numbers small

Take the remainder after every multiplication. Multiplying still gives the right remainder at the end. The count stays below `10^9 + 7` and each factor is at most 499,500, so the product fits in 64 bits. It doesn't fit in 32: a 32-bit product goes wrong at 8 orders.

Division is different. Multiplying all the factors gives a closed form, `(2n)! / 2^n`. It is tempting to take the remainder of the factorial and then divide. A small case shows the problem. 20 / 4 is 5, but the remainder of 20 by 7 is 6, and 6 / 4 isn't 5. On `n = 7` that mistake gives a wrong answer. Here we halve `2i × (2i - 1)` before any remainder is taken, so the division is exact.

### Cost

One loop runs `n` times with constant work each, so this is O(n) time. It keeps a few numbers, so it is O(1) space.
