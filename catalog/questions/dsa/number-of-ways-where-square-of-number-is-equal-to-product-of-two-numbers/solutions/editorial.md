## Count the products of pairs

Checking one triplet is easy: square one number, multiply two others, compare. The trouble is how many triplets there are.

The simplest way takes each number in one array and tries every pair in the other. With 1,000 numbers on each side, that is 1,000 squares against about 500,000 pairs. Doing it for both kinds takes about a billion checks.

Most of that work is repeated. For `nums1 = [10, 40]` and `nums2 = [20, 5, 20]`, we multiply the three pairs of `nums2` to test 10. Then we multiply the same three pairs again to test 40. The products never change, because they don't depend on the number we square.

So multiply each pair once and keep the results. A square doesn't need to know which pairs match it, only how many. That gives one job, done in two parts:

1. Multiply every pair of positions in one array. In a table, count how many pairs give each product.
2. Square each number in the other array. Look the square up in the table and add its count.

Do this once with the pairs from `nums2`, for the first kind. Then swap the arrays and do it again for the second kind.

The picture below runs both turns. Watch the count for 100 reach two before any number is squared. Then 10 collects both pairs with one lookup.

<figure data-figure="count-then-look"></figure>

A table that finds a value by its key like this is called a hash map.

### Why the count is right

Each pair with `j < k` is multiplied exactly once, so the table holds the true number of pairs for every product. Each number then adds the pairs that match its own square. So every triplet is counted once, by the one number it squares.

Repeated values need no special care. The two 20s sit at different positions, so each forms its own pair with 5, and each is squared on its own.

### The position used twice

The inner loop must start at `j + 1`. If it starts at `j`, a position can pair with itself, and that product is always a perfect square. The picture below shows this on `nums1 = [2]` and `nums2 = [2, 5]`, where the answer is 0.

<figure data-figure="self-pair"></figure>

One more trap is size. Two numbers near 100,000 multiply to about 10 billion, which overflows a 32-bit integer. Use a 64-bit type for the products and the squares in C++ and Java.

### Cost

Let n and m be the two lengths. The pairs take about n²/2 + m²/2 multiplications. Each one updates the table in constant time on average. The lookups add only n + m more. So this is O(n² + m²) time, about a million steps at the limit.

Every pair may have its own product, so the tables take O(n² + m²) space.
