## Try every four positions

Loop over every choice of positions for `a`, `b`, `c` and `d`. Skip any choice that reuses a position, since all four must be different elements. For the rest, check whether `nums[a] * nums[b]` equals `nums[c] * nums[d]`, and count the matches. This is correct, but with 1000 numbers there are about a trillion choices. It takes O(n⁴) time and O(1) space.

## Count pairs by product

Every valid tuple is made of two different pairs with the same product. So group the pairs by product. Walk over every two different positions `i < j`, multiply `nums[i]` and `nums[j]`, and add one to that product's count in a dictionary.

Take a product with k pairs. Any two different pairs from those k can form a tuple. There are k times (k minus 1) ordered ways to pick the first pair and the second pair. Each pair can be written in two orders, so each choice gives 2 times 2, which is 4 tuples. So the product contributes 4 times k times (k minus 1). Add that over all products.

Walk-through on `[2, 4, 8, 16]`. The six pairs have products 8, 16, 32, 32, 64 and 128. The product 32 has two pairs, (2, 16) and (4, 8). So it gives 4 times 2 times 1, which is 8. Every other product has one pair and contributes 0. The answer is 8.

Building the dictionary takes O(n²) time and, in the worst case, O(n²) space for the products.
