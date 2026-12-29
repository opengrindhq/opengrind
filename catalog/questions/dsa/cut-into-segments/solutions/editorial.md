## Try every piece, then cut what is left

The hard part is that no single piece is safe to pick. Take a rod of 9 with pieces 6, 4 and 3. Cutting the longest first gives 6 and 3, but three 3s are better. It can also get stuck. On a rod of 10 with pieces 7, 5 and 2, it cuts 7, then 2, and leaves a scrap of 1.

So don't pick. Think about one cut instead. The picture below cuts each piece off the end of the rod of 9.

<figure data-figure="one-cut"></figure>

After one cut, the same question remains for a shorter rod. The count is that one piece, plus the most pieces the shorter rod can make. Work that out for each piece that fits, and keep the largest.

A leftover of 0 makes 0 more pieces. A leftover that can't be cut exactly gives `-1`, and we skip it.

Step through the picture. Each step adds one piece to what the blue length makes, and gives the count for the purple one. Watch the two orange boxes at the end. Both ask about length 3, and each is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every order of cuts gets tried. It is also the problem. Cutting 6 leaves the same length as cutting 3 and then 3, so the same lengths are solved again and again.

With shortest piece `s`, up to three choices repeat for as many as `n / s` cuts. That is O(3^(n / s)) time, and O(n / s) space for the call stack. A rod of 50 with pieces of length 1 never finishes.

## Fill a table by rod length

The length left is all that matters, not which cuts led to it. A rod has only `n + 1` lengths, counting 0. So work out each length once and store the answer.

Every length needs only shorter ones. If we go from short to long, each answer is ready before it is read. This is dynamic programming: solve the small cases once, and build the larger ones from them.

Step through the picture. Each step fills one box, shown in purple. An arrow comes in from the box one piece back, and adds that piece. A crossed-out box can't be cut exactly, so no arrow leaves it.

<figure data-figure="boxes"></figure>

Box 6 shows why every piece must be compared. One piece of 6 fits perfectly, but it gives a count of 1. Looking back by 3 gives 2.

### Why nothing is missed

Any way of cutting a length has some last piece. Take it off, and what remains is one of the boxes we look back at. That box already holds the most pieces for its length. So the largest of them, plus one, is the most for this length.

The mark for impossible lengths needs care. Adding a piece to a box that says `-1` gives 0, which looks like a real count. On a rod of 3 with only pieces of 2, that mistake returns 0 instead of `-1`. Check the box before adding.

Box 0 must say 0. Every exact cutting ends there, so without it no other box can fill.

### Cost

Each of the `n` lengths tries three pieces, which is constant work. That is O(n) time. The table has `n + 1` boxes, so it is O(n) space.
