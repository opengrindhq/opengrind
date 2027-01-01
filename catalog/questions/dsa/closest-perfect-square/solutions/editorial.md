## Try the squares in order

Each number has a closest perfect square, but you don't know which one it is. It may be below the number or above it.

The simplest way is to go through the squares from the start: 1, 4, 9 and so on. Measure how far each one is from the number, and keep the closest.

When can you stop? Squares only grow. So the first square that reaches the number is the last one worth measuring. Every later square is farther away.

The picture below does this for the first example, one distance at a time. Blue cells are measured, and the green cell is the closest square. Crossed-out cells are never measured.

<figure data-figure="every-square"></figure>

Don't stop one square early. For 21, the first square past it is 25, and 25 is the answer.

For a number `N`, this tries about √N squares. With `T` numbers it takes O(T × √N) time. For a billion that is 31,623 squares for one number, and almost all of them are far away. Beyond the output it needs O(1) space.

## Measure only the two neighbours

Look at where 21 falls. It sits between 16 and 25. Any smaller square is beyond 16, and any larger one is beyond 25. So only these two can be the closest.

The picture below shows the two distances, then the distance to the next square on each side.

<figure data-figure="neighbours"></figure>

The square root finds both neighbours at once. Round the root of `N` down to get `low`. Then `low × low` is the largest square that is at most `N`, and `(low + 1) × (low + 1)` is the first square past it. A root rounded down is called the integer square root.

The picture below runs the same example again. Each row now has only two measured cells. The rest are ruled out without any work.

<figure data-figure="two-distances"></figure>

### Why it is correct

`N` is never below the first neighbour, and always below the second. Every other square lies outside that pair, so reaching it means passing one of them first. It must be farther away.

There is never a tie. The two neighbours are `2 × low + 1` apart. That is an odd number, so no whole number sits exactly halfway between them.

A perfect square needs no special case. For 16, the root is exactly 4, so the distance below is 0 and it wins.

The trap is to round down and stop there. For 24 that reports 16, which is 8 away. The answer is 25, only 1 away.

### Cost

Each number takes one square root, two multiplications and one comparison. That is O(1) time per number and O(T) for `T` numbers. Beyond the output it uses O(1) space.

In C++, Java and JavaScript the root comes back as a decimal. The code nudges `low` down or up if rounding left it one off. In the range of this question that never happens, but it is a safe habit for larger numbers.
