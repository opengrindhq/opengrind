## Try every piece

A letter with a negative cost lowers a piece, but it can also join two good stretches. So we can't tell at a glance where the best piece starts or ends.

The simplest way is to try them all. Fix a start, then stretch the piece to the right. Look up each new letter in the price list, or use its place in the alphabet if it isn't there. Add that cost to the total and keep the largest total seen. Begin with 0, the cost of the empty piece.

The picture below does this on `zxq`, where `x` costs -5. Each cell of the grid is one piece: its row is the start, its column the end.

<figure data-figure="every-piece"></figure>

It is correct, because no piece is skipped. But 100,000 letters have about 5 billion pieces. That is O(n²) time and O(1) space, which is too slow. We need a way to rule out many pieces without adding them up.

## Running cost, restarted when it goes negative

The grid was filled by rows, one start at a time. Look at one column instead: all the pieces that end at the same letter. Only the best of them can be the answer.

The picture below uses `dycxex`, where `x` costs -2 and `y` costs -9. It compares two pieces that end at the same `c`. Watch what the later letters do to each.

<figure data-figure="same-end"></figure>

Both pieces gain the same letters from here on, so the one ahead stays ahead. All that separates them is the part in front. If it costs less than zero, drop it and start fresh. If it costs more than zero, carry it on. At exactly zero, both choices give the same cost.

So one number is enough: `running`, the cost of the best piece that ends at the current letter. At each letter, `carried` is `running`, or 0 if `running` is negative. Then `running` becomes `carried + cost`, and `best` remembers the largest value seen.

The picture below walks the same string, one column at a time. Watch the `c`, where the old piece is dropped. Then watch the first `x`, which costs -2 but is worth taking to reach the `e`.

<figure data-figure="walk"></figure>

This is Kadane's algorithm, run on costs instead of numbers.

### Why nothing is missed

Every non-empty piece ends at some letter, and `running` was the best cost ending there. The empty piece is covered by starting `best` at 0. So `best` is the highest cost of all. A start is crossed out only when another start does at least as well for every later end.

### When no piece is worth taking

A tempting version starts `best` at the first letter's cost. On `dd`, where `d` costs -5, it returns -5. But the empty piece costs 0, so the answer is 0.

The picture below walks `pq`, where both letters cost less than zero. `running` goes negative, but `best` never leaves 0.

<figure data-figure="below-zero"></figure>

### Cost

Each letter takes one lookup, one addition and two comparisons, so this is O(n) time. The price list never holds more than 26 letters, and the walk keeps two numbers. That is O(1) space.
