## Turn each box into three faces

Sort a box's three sides as a, b, c with a at most b at most c. It can lie on three faces: a by b with height c, a by c with height b, or b by c with height a. Treat each face as its own item. That gives 3n items. A stack of items is a valid stack of boxes, because one type may be used again in a different turn.

## Longest chain of faces

Item x can go under item y only when both base sides of x are strictly smaller than those of y. So a stack is a chain of items, each strictly smaller than the one below on both sides.

Sort the items by base, largest first, and walk through them in that order. For each item, the best stack that ends with it on top is its own height plus the tallest stack among earlier items whose base is strictly larger on both sides. Take the best value over all items.

On the first example, the box at index 0 has sides 2, 3, 4. Its faces are 3 by 4 (height 2), 2 by 4 (height 3) and 2 by 3 (height 4). The box at index 2 has sides 1, 2, 3, so its faces include 1 by 2 (height 3). The best chain is the 3 by 4 face at height 2, then the 2 by 3 face at height 4 from the same box at index 0, then the 1 by 2 face at height 3 from index 2. That is 2 + 4 + 3 = 9.

Equal bases never chain, because the check is strict on both sides.

Time is O(n^2) for n box types, since there are 3n items and each one checks the earlier items: about 180,000 checks at the largest size. Space is O(n) for the items and their best values.
