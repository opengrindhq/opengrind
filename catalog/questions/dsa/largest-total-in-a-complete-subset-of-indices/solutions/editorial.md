## Multiply every pair

Whether two positions may go together depends on their product. Nothing in the list shows which positions those are.

The simplest way is to try them all. Take one position, multiply it by every position, and add up the values wherever the product is a perfect square.

But must those partners be compatible with each other too? Yes. Say `i × a` and `i × b` are both squares. Their product, `i × i × a × b`, is a square as well. Divide out `i × i`, and `a × b` must be a square. So one position's partners, itself included, form a complete set. No complete set that holds `i` can be larger.

The picture below fills one row of products for each position. Green products are squares. Watch for rows that are green in the same columns.

<figure data-figure="every-row"></figure>

Rows 2 and 8 find the same set, and so do rows 1, 4 and 9. We pay for a whole row each time. For 10,000 positions that is 100 million products. This takes O(n²) time, and O(n) space for one row and the squares to test against.

## Group the positions by their squarefree part

Divide each position by the largest perfect square that goes into it, and look at what is left over. Position 8 is 2 × 4, so it leaves 2. Position 2 also leaves 2. **Two positions are compatible exactly when their leftovers match.**

The picture below finds the leftovers. The square 4 visits only its own multiples, then 9 does the same.

<figure data-figure="leftovers"></figure>

Equal leftovers now mark the sets. So we keep one running total for each leftover and go through the list once. In the next picture, each position fills one cell. The brute force filled a whole row for it.

<figure data-figure="one-total"></figure>

The leftover is called the squarefree part, because no square bigger than 1 divides it. Visiting the multiples of each square in turn is a sieve.

### Why it is correct

Take two positions that both leave `k`. Each is `k` times a square, so their product is `k × k` times a square. That is a square.

Now take different leftovers. Neither holds any prime twice, so some prime is in one and not in the other. The product then holds that prime an odd number of times, and a square never does.

So a complete set stays inside one leftover. Every value is positive, so taking all of its positions is best.

The near miss is dividing out only 4. It looks right on short lists, but 9, 25 and 49 are squares too. With nine values, `[1, 1, 1, 1, 1, 1, 1, 1, 10]`, it leaves position 9 on its own and returns 10. Positions 1, 4 and 9 together give 12.

Totals need 64 bits: 100 positions of 10⁹ each add up to 10¹¹.

### Cost

The square 4 visits a quarter of the positions, 9 visits a ninth, 16 a sixteenth. All of them together make fewer than `n` visits. Adding up the values is one more pass. So this takes O(n) time. The leftovers and the totals take O(n) space.
