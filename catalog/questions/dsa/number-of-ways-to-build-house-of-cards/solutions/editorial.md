## Build every house

A row of `t` triangles costs `3t - 1` cards: 2, 5, 8, 11 and so on. The hard part is that a row that looks fine can leave cards that no narrower row can use.

So the simplest way is to try everything. Choose the bottom row, then a narrower row on top of it, and keep going. A build ends in one of two ways. With no cards left, it is a finished house. With cards left and no row that fits, it is a dead end.

The picture below builds every house for `n = 13`. Each line says how many triangles the next row has.

<figure data-figure="build-up"></figure>

Two builds use up all the cards: a row of 1 on a row of 4, and a row of 2 on a row of 3. They are the two houses in the question's picture.

Rows only get narrower going up, so a set of row sizes can be stacked in one way. That is why no house is counted twice.

The trouble is the number of builds. There are about `n / 3` row sizes, and each is either in the house or not. So the time is at most O(2^(n/3)). For `n = 250` it already makes over a million calls, and for `n = 500` there are 25,008,984 finished houses to walk through. The rows in one build cost more and more, so there are at most about √n of them, and the call stack takes O(√n) space.

## Count by row size

We only need how many houses there are, not what each one looks like. So keep one count for each number of cards from 0 to `n`: how many houses use exactly that many.

Now allow the row sizes one at a time, narrowest first. Say a row of `t` costs `c` cards. Every house of `s` cards is one of two kinds:

- It has no row of `t`, so it was already counted.
- It has a row of `t` at the bottom. The part on top uses `s - c` cards, and all its rows are narrower.

No house is both. So the new count for `s` is the old count for `s` plus the old count for `s - c`.

The picture below runs `n = 13`. Each step allows one more row size and writes a new line of counts. Watch the blue counts: each belongs to houses that the new row can go under. The purple boxes are where they land, `c` cards further on.

<figure data-figure="counts"></figure>

The first line has a 1 at 0 cards, for "build nothing". A row with nothing on it reads this 1: that is the house made of that row alone. Without that 1, every count would stay 0.

Building each count from smaller ones already worked out is called dynamic programming. When each item is used at most once, like each row size here, it is known as the 0/1 knapsack.

### One row, from the top down

Each line reads only the line above, so one row of counts is enough if we update it in place. But the count for `s - c` must still be the old one when we read it.

It sits to the left of `s`. So walk from `n` down to `c`, and it hasn't changed yet. The picture runs this for `n = 7`. The blue box is never an orange one.

<figure data-figure="down"></figure>

### The wrong direction

Walk upwards, and the box you read may already include this row. The picture shows it for `n = 4`. The code puts a row of 1 on a row of 1 and returns 1, but the answer is 0.

<figure data-figure="up"></figure>

### Where to stop

A row may cost exactly `n`, and then it is a house by itself. For `n = 11`, the only house is one row of 4 triangles. Stopping one row size early returns 0. The widest row you can pay for has `(n + 1) / 3` triangles, rounded down.

### Cost

There are about `n / 3` row sizes, and each visits at most `n` counts. That is O(n²) time, about 42,000 small steps for `n = 500`. The row of counts takes O(n) space.
