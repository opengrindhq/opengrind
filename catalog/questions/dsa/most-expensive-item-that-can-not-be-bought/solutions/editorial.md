## Check each price in order

It is easy to find prices you can't make. The hard part is knowing you have found the largest, because there is always a higher price to check.

Go up from 1 and decide each price from the smaller ones. The last item you buy costs `first` or `second`. Take it away, and what is left must be a price you can make.

When can we stop? Once `first` prices in a row can be made, add one more `first` to each. That makes the next `first` prices, and then the ones after them. So no gap can come later.

<figure data-figure="in-order"></figure>

Watch 7 turn red after two green prices. Then 8, 9 and 10 make three in a row, and the search is over.

Stopping by a guess is the trap. Checking up to the sum of the two prices looks far enough, but on `three-and-seven` it returns 8.

<figure data-figure="too-early"></figure>

The search looks at fewer than `first × second` prices and stores each result. That is O(first × second) time and space. For two primes near 10,000, that is almost 100 million prices.

## Find where each remainder starts

Checking prices one at a time hides a pattern. Write them in rows instead, one row for each remainder after dividing by `first`. A step to the right adds one `first`.

Adding `first` never changes the row. So each row has one starting point: the first multiple of `second` in it. Every price from there on can be made, and nothing before it can.

The picture below uses 7 and 5. Watch each multiple of 5 land in a new row.

<figure data-figure="each-row"></figure>

Why always a new row? Two multiples of 5 in the same row would differ by a multiple of 7. That needs 7 copies of 5 between them, because 7 is prime and doesn't divide 5. Here we try only 0 to 6 copies, so no two share a row, and the seven rows all get a start.

The answer is the largest start, less one `first`. That is the last red price in the row that starts latest. Returning the start itself is a common slip, and that price can be made.

There is one multiple to place for each row, so this is O(first) time. The list of starts takes O(first) space.

## Product minus sum

The largest start needs no search. More copies cost more, so it is always the last one placed: `first - 1` copies of `second`.

<figure data-figure="by-formula"></figure>

Step back one `first` from it, and the answer is `first × second - second - first`. Swapping the two prices gives the same result, so their order doesn't matter.

Check it on the first example: 15 − 5 − 3 = 7. For 2 and 3 it gives 6 − 3 − 2 = 1, the smallest answer there is.

This number has a name, the Frobenius number of the two prices. The formula needs only that no integer above 1 divides both prices, and two different primes always meet that.

It takes O(1) time and O(1) space. The product stays under 100 million, so a 32-bit integer holds it.
