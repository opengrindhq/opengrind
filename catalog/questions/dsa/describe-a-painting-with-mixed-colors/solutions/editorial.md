## Look at every position

Segments overlap in any way they like, and they come in any order. So it isn't clear where one piece of the painting ends and the next begins.

The plain way is to look at every spot. Call the stretch from `x` to `x + 1` one spot. Ask every segment whether it covers that spot, and collect the colors that do. Then compare them with the colors of the spot before:

- The very same colors: the current piece grows by one.
- Different colors: a new piece starts.
- No colors: the spot is bare and belongs to no piece.

The picture below walks the fourth example, one spot at a time. Watch spot 4. The sum doesn't move there, yet a new piece starts.

<figure data-figure="every-spot"></figure>

This is correct, because no spot is skipped and the colors themselves are compared. But it is slow. With `n` segments and a last end of `W`, it asks about `n × W` questions. For 20,000 segments on a line of 100,000, that is 2 billion. The time is O(n × W). The space is O(n), for the colors on one spot.

Many of those questions are wasted. In the picture, half of the spots only repeat the one before.

## Sweep the change points

The colors can change only where some segment starts or ends. Between two such positions nothing starts and nothing stops. So the whole stretch between them has one set of colors, however long it is.

We don't need the segments for this, only their changes. A segment adds its color to the sum at `start` and takes it away at `end`. Keep one box for each of these positions, holding the change of the sum there. The picture below fills the boxes, one segment at a time.

<figure data-figure="write-changes"></figure>

Look at box 4. One segment ends there and two others start. Their changes add up to 0, but the box stays. It still marks a place where the colors change.

Now put the boxes in position order and keep a running sum. Add a box's change, and you have the sum for the whole stretch up to the next box. If the sum is above 0, that stretch is a piece. If it is 0, the stretch is bare, because every color is positive.

Watch the shaded stretch in the picture below. It jumps from box to box, where the first approach took one spot at a time.

<figure data-figure="walk"></figure>

Recording changes at the ends and adding them up in order is called a **sweep line**. The boxes of changes are a **difference array**, kept only for the positions that matter.

### Why every stretch is its own piece

Inside a stretch the colors stay the same, so no piece needs to be cut there. At a box, some segment starts or ends. Its color is used by no other segment, so the set of colors really does change. So each covered stretch is exactly one piece, and there can't be fewer.

### The trap: equal sums

It is tempting to join two pieces that touch when their sums match. The picture below does that on the test `same-sum-neighbours`. Colors 3 and 9 cover the left half, and colors 4 and 8 cover the right half. Both add up to 12.

<figure data-figure="joined"></figure>

Throwing away a box whose change is 0 makes the same mistake. Keep every box, and never compare sums.

### Cost

There are at most `2n` boxes. Filling them and walking over them is quick. Putting them in order takes the most time, so the total is O(n log n). The boxes take O(n) space. The length of the line no longer matters.

Up to 20,000 colors of up to a billion can mix on one spot. That sum needs a 64-bit integer.
