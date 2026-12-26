## Try every order of the pieces

The pieces come in any order, and nothing says which goes first. The plainest answer is to try them all.

Join the pieces in one order and compare the result with `arr`. If they are equal, return `true`. If no order works, return `false`. The picture below tries orders for `arr = [8, 9, 10, 11]` until one fits.

<figure data-figure="every-order"></figure>

It is correct, because the order we need is one of those we try. But `k` pieces have `k!` orders: 6 for three pieces, and over 3.6 million for ten. Each order also joins and compares all `n` numbers. That is O(k! · n) time, and O(n) space for the joined list, when the orders are made by swapping pieces in place. The Python and JavaScript versions copy lists of pieces instead. That adds up to O(k²) steps for each order, and O(k²) space.

Look at order two again. `[10, 11]` was already wrong at the front, and we still joined the rest behind it.

## One walk with a map

The first number of `arr` must come from the front of some piece. No number repeats, so at most one piece starts with it. That piece has to go first, and there is nothing to choose.

The same holds after each piece we place. The next one must begin right behind it, and again at most one piece can.

### Find the piece in one step

We need to find a piece by the number it starts with. A hash map stores a value under a key and finds it again in one lookup. So file each piece under its first number.

The picture below does this for `arr = [5, 6, 7]` and the pieces `[6, 5]` and `[7]`. Watch what the finished map has for the 5.

<figure data-figure="map"></figure>

These pieces hold the same numbers as `arr`, yet the answer is `false`. So sorting both sides and comparing them is not enough. It ignores the order inside a piece.

### Walk along arr

Start at position 0. Look up the number there. If the map has no piece for it, return `false`. If it has one, compare the piece's numbers with `arr` from this position on. Any difference means `false`. If all are equal, move past the piece and repeat.

<figure data-figure="walk"></figure>

### Compare every number

The lookup only proves that the piece's first number is right. The picture below runs a version that stops there, on `arr = [9, 8, 4]` with the pieces `[9]` and `[8, 6]`.

<figure data-figure="length-only"></figure>

The correct code compares `[8, 6]` with `[8, 4]` and returns `false`.

### Why it is correct

At every position at most one piece can go, so each step is forced. If a step fails, no other order could have done better. If the walk reaches the end, the pieces placed spell out `arr`. No piece is left over either, because all the lengths add up to the length of `arr`. And no piece is used twice, since its first number appears only once in `arr`.

### Cost

Filling the map takes one step for each piece. The walk then compares each number of `arr` at most once. That is O(n) time on average, for `n` numbers. The map has one entry for each piece, and there are at most `n` pieces, so the space is O(n).
