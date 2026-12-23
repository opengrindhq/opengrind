## Try every first piece

The hard part is that no piece length is safe to sell first. The best price per inch can mislead. Take a 5-inch rod with prices 3, 3, 11, 8 and 9. The 3-inch piece is the best value, and the 2 inches left sell for 3 as one piece. That makes 14. Cutting those 2 inches in half makes 17.

So decide one thing only: how long is the first piece? It can be 1 inch, 2 inches, and so on up to the whole rod. What is left is a shorter rod, with the same question. So a rod makes the price of its first piece plus the most the rest can make. We keep the largest of these. A rod of 0 inches makes 0.

Step through the picture, which cuts a 3-inch rod with prices 1, 2 and 9. Each line down cuts off a first piece, and the number on the line is its length. The pink box is the rod being cut, and the blue one is what is left. Watch for the two orange boxes. Both ask what a 1-inch rod makes, and the second is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every way to cut the rod starts with some first piece, and each one is tried. "Not cutting" is there too, as a first piece as long as the rod.

It is also slow. Every inch mark can be cut or left alone, so there are 2^(length - 1) ways, and the recursion walks them all. That is O(2^length) time. The calls go `length` deep, so space is O(length).

## Best total for each length

A 1-inch rod makes the same money however we came to have it. So work out each length once and keep the answer. A rod of `length` inches has only `length` shorter rods to know about.

Keep one box for each length, holding the most money that rod can make. The rest is always shorter than the rod being cut. So fill the boxes from the shortest rod up, and every box we read is already final.

Step through the picture, with prices 3, 5, 10 and 11. Purple is the first piece and blue is the rest. The arrow starts at the box of the rest and adds the piece's price. The box being filled is orange, and it turns green once every first piece has been tried.

<figure data-figure="order"></figure>

Look at box 2. A 2-inch piece sells for 5, but the box says 6, because two 1-inch pieces make more. That is why we add the box of the rest and not its price. One lookup covers every way to cut the rest. Working out small answers once and building larger ones from them is called dynamic programming.

### Why nothing is missed

Take the best way to cut a rod, and look at its first piece. The rest of that plan must make the most its length can, or we could swap in a better one. So the best plan is that piece's price plus a box, and we try every piece.

Two near-misses fail here. Trying only one cut adds two prices and never looks further. With prices 3, 9, 9, 7, 10 and 10 it finds 18, but three 2-inch pieces make 27. Stopping `k` before `size` forgets the uncut rod. With prices 1, 2, 3 and 100 that loses the 100.

Mind the index too. A piece of length `k` has its price at `price[k - 1]`.

### Cost

A rod of `size` inches has `size` first pieces to try. Adding 1 + 2 + … up to `length` gives about half of `length²`, so this is O(length²) time. The boxes take O(length) space.
