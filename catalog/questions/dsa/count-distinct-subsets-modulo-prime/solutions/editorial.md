## Try every choice of positions

A choice is any set of positions, so there are 2 to the power of `N` of them. For each one, collect the values at its positions and check that none repeats. Count the choices that pass.

This is correct, and it is easy to get right, so it is a good first answer. It is also hopeless at the limits: 2 to the power of 20 is about a million choices, and `N` can be 100,000.

## Count each value, then multiply

Look at one value that appears `c` times. A valid choice takes none of its positions, or exactly one of them. That is `c` plus one ways, whatever the other values do. A value that appears once gives two ways: leave it out or take it.

Two values never limit each other, because the positions of one value don't affect the choice for another. So the counts multiply. Count the values with a map, then multiply `c + 1` for each one, reducing modulo 1,000,000,007 after every step so the number stays small.

On the example `[2, 2, 3]`: the value 2 appears twice, giving 3 ways, and the value 3 appears once, giving 2 ways. The product is 6. The six valid choices are: nothing, the first 2, the second 2, the 3, the first 2 with the 3, and the second 2 with the 3.

Time is O(N), one pass to count and one pass over the distinct values. Space is O(N) for the counts. The limits are small enough that the constant factors don't matter.
