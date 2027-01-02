## Two halves of one row, and one product

Both answers use the same integers, 1 to `n`, but they are hard in different ways. The sum is easy to get, and the question is how little work it needs. The product is soon far too large to hold.

### The sum

The plain way is a loop that adds each integer to a total. That is `n` additions, at most 10,000, so it is fast enough here. It still does work for every integer, and the sum doesn't need that.

The row is awkward only because its numbers differ. Write it again backwards, and each column has the same sum. The picture below shows it for `n = 5`. Watch what happens to the two numbers as we move one column right.

<figure data-figure="turned-row"></figure>

There are `n` columns, and each adds up to `n + 1`. The two rows together hold `n × (n + 1)`, and one row is half of that:

`n * (n + 1) / 2`

The division never leaves a fraction, because it splits two equal rows. For `n = 1` it gives 1 × 2 ÷ 2 = 1, as it should.

### The product

Multiplying all the integers first and dividing once at the end would be correct. But the product of 1 to 10,000 has more than 35,000 digits. Ordinary integer types can't hold it, and types that can get slower as it grows.

We only need the remainder, so we can throw the rest away as we go. The picture below shows why, with a modulus of 5. The modulus is the number we divide by. Watch which boxes can't change what is left.

<figure data-figure="whole-fives"></figure>

So keep one `product`. For each `k` from 2 to `n`, multiply by `k`, then keep only the remainder. The passes up to `k = 12` stay below the modulus. The next picture takes the four after them, up to `n = 16`. Watch how small the blue numbers stay.

<figure data-figure="keep-it-small"></figure>

### Why it is correct

After each pass, `product` is the remainder of 1 × 2 × … × `k`. The whole copies thrown away would only have made more whole copies later. So the last pass leaves the remainder of the full product.

For `n = 1` the loop never runs, and `product` is still 1.

### Two near misses

**The wrong modulus.** It is easy to type 1,000,000,000 and lose the 7. Every `n` up to 12 still works. The test `factorial-13` is the first to catch it.

<figure data-figure="short-modulus"></figure>

**A 32-bit product.** After the remainder, `product` fits in 32 bits. Just before it, `full` may not: at `k = 13` it is about 6.2 billion, and a signed 32-bit integer stops near 2.1 billion. `factorial-13` catches this too. So C++ uses `long long` and Java uses `long`. The largest `full` is about 10 trillion, which a JavaScript number still holds exactly.

### Cost

The sum takes three operations for any `n`, so O(1) time. The product takes one multiplication and one remainder for each `k`, so O(n) time. Both use O(1) space.
