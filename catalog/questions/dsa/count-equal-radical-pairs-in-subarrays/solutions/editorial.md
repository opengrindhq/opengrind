## Count each range from scratch

Two things are hard here. Comparing sets of primes is clumsy, and there can be 30,000 ranges to answer.

Take the sets first. Multiply a value's different primes together, each used once. For 12 = 2 × 2 × 3 that gives 2 × 3 = 6, and for 6 it also gives 6. A number splits into primes in only one way, so equal products mean equal sets of primes. This product is called the **radical**. The radical of 1 is 1.

To find it, divide out each prime in turn, starting from 2. Stop when the prime times itself passes what is left. Anything above 1 that remains is one last prime, so multiply it in too.

Now one range is easy. Walk its positions and keep a count of each product seen so far. A new value pairs with every earlier value that has the same product, so add that count to the total.

The picture below answers the three ranges of the first example this way. Watch the grid: positions 1 to 3 are read for the first range, then read again.

<figure data-figure="recount"></figure>

Each pair is counted once, when its later position is read. Finding the products costs O(n √V), where V is the largest value. The walks cost O(q × n) for q ranges. With 30,000 of each, that could reach 900 million reads. The space is O(n + q).

## Order the ranges and move one window

Ranges overlap, and each fresh start throws away counts we could have kept. So keep one window, a stretch of positions with its counts, and move its ends from one range to the next.

One move changes the pair total by a number we already have:

- **A position joins.** It pairs with every value inside that has its product. Add that count, then raise it by one.
- **A position leaves.** Lower its count by one. What remains is the number of partners it had, so take that off the total.

The picture below moves one window through the first example. Watch the pair total when a position joins or leaves.

<figure data-figure="slide"></figure>

Each move costs the same small amount, so only the number of moves matters. On this tiny example the moves save nothing. On a long list they save a lot, if the ranges come in a good order.

### Choosing the order

We know every range before we start, so we may answer them in any order. Cut the positions into blocks of about √n. Group the ranges by the block that holds their left end. Inside a block, go by right end: smallest first in one block, largest first in the next.

The picture below uses the fourth example, with six ranges over nine positions.

<figure data-figure="order"></figure>

In the order asked, the two ends would move 47 positions in all. In this order they move 25. Answering ranges in this order is called **Mo's algorithm**.

### Why it's correct

The order never changes an answer. After the moves, the window is exactly the range, and its total counts every twin pair inside. Each answer is stored under the range's own number, so the list comes back in the order asked.

The trap is matching equal values instead of equal products. On `[2, 4, 9, 6, 6]` that finds only the two 6s and returns 1. The pair 2 and 4 is missed, and the answer is 2.

### Cost

Inside a block, the left end moves at most √n for each range. The right end crosses the list at most once for each block, and there are about √n blocks. That makes O((n + q) √n) moves, about 10 million at the limits instead of 900 million. Sorting the ranges adds O(q log q), and the products add O(n √V).

The products, the counts, the order and the answers take O(n + q) space.
