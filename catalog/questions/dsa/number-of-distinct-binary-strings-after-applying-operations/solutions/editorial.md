## Explore every reachable string

An operation can be repeated, and two different orders of operations can give the same string. So counting operations doesn't count strings.

The direct way is to collect the strings themselves. Keep a set that starts with `s`. Take a string from it, flip each window in turn, and add every result that isn't there yet. When no string is left to work on, the set holds everything `s` can become.

The picture below runs this on the first example. Watch how often a flip turns purple: that string was in the set already.

<figure data-figure="search"></figure>

The search makes 24 flips to find 7 new strings. In its second half it finds nothing.

The bigger problem is the size of the set. With `k = 1` every letter can be flipped alone, so all `2^n` strings are reachable. That is O(2^n × n) time and O(2^n) space, hopeless for 100,000 letters.

## Add one window at a time

Flipping a window twice puts it back. The order of the flips doesn't matter either, because each letter only cares how many times it was flipped. So a result is decided by one yes or no for each window: flip it or leave it.

Can two different choices still give the same string? Take the windows from left to right. Every later window starts further right, so this window is the last one that can change its own first letter.

That gives a way to list the strings with no repeats. Start with `s` alone. For each window, flip it in every string of the list, and add the results. The picture below does this on the first example. Compare the two strings in each row, then compare different rows.

<figure data-figure="doubling"></figure>

### Why every flipped string is new

The two strings in a row differ in the window's first letter. Strings in different rows already differ in an earlier letter, and this window can't touch those. So no string repeats, and each window exactly doubles the list.

Three windows give 2 × 2 × 2 = 8 strings. The letters of `s` never mattered, only its length and `k`.

This version never adds a string twice, but it still builds each one. Its time and space are O(2^n × n) at worst.

## Count the windows and raise two to that power

We only need the length of the list, not the strings. It starts at 1 and doubles once for each window.

A window can start at positions 0 to `n - k`, which makes `n - k + 1` windows. The answer is `2^(n - k + 1)`, modulo `10^9 + 7`. Leaving out the `+ 1` misses the last window: on `example-2` that gives 1, but one window fits and the answer is 2.

Doubling 100,000 times would be fast enough. There is a shorter way, because all the factors are equal. Pair them up and every pair has the same product, so one multiplication does the work of many. The picture below does this for a longer string with nine windows.

<figure data-figure="squaring"></figure>

This is fast exponentiation, also called repeated squaring. Nine factors took four rounds.

Take the remainder after every multiplication. It doesn't change the final remainder, and it keeps the numbers small. A product of two remainders still needs a 64-bit integer.

### Cost

Each round halves the number of factors, so there are about log n rounds: 17 for 100,000 letters. That is O(log n) time and O(1) space.
