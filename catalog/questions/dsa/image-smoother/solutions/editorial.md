## Look through the whole grid for each pixel

The averages are easy to work out. The two hard parts are the pixels at the edges, which touch fewer others, and keeping the old brightness safe while new values are written.

Start with the plainest way. For each pixel, go through the whole image. A pixel is this one, or touches it, when it is at most one row and one column away. Add those up, count them, and divide.

The picture below runs this on the fourth example. Watch how much of the grid is grey: those pixels are looked at and then left out.

<figure data-figure="whole-grid"></figure>

The answer is right, because every touching pixel is found and no other is kept. But an image of 200 × 200 has 40,000 pixels, and each one looks at all 40,000. That is 1.6 billion looks. For `m` rows and `n` columns the time is O(m²n²). The new grid takes O(mn) space.

## Average the existing cells of each 3 by 3 block

We already know where the touching pixels are. They are one step up, down, left, right or diagonally away. So a pixel and everything that touches it fit in the 3 × 3 block around it, and nothing outside that block needs a look.

It is tempting to save memory and write each average straight into `img`. The picture below shows why that fails. Watch the second pixel of the top row. It should add the 9 beside it, but that 9 has already become a 5.

<figure data-figure="in-place"></figure>

So keep two grids. Every average reads `img`, which never changes, and is written to `out`. Now the order of the pixels doesn't matter.

At the edges, part of the block is outside the image. The code skips those places and counts only the pixels it adds. That `count` is the divisor.

The picture below runs this. Watch the count: 4 in a corner, 6 along an edge and 9 in the middle.

<figure data-figure="block"></figure>

Always dividing by nine is the usual slip. On the first example it gives 20 ÷ 9, which rounds down to 2, and the answer is 5. Copying the edge pixels unchanged is another, and the `skips-border` test catches it. An image with one row or one column has blocks of only 1, 2 or 3 pixels, and counting handles those too.

Each of the `mn` pixels checks nine places, whatever the size of the image. So the time is O(mn). For a 200 × 200 image that is 360,000 checks instead of 1.6 billion. The new grid takes O(mn) space.
