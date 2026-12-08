## Find the longest run of equal values

Because the list is sorted, equal values sit next to each other. Scan once and find the longest run of one value; call its length `m`. The list has `n` elements.

Every removal takes two elements with different values, so each removal can take at most one copy of that common value. The other `n - m` elements are the only ones it can pair with. If `m` is more than half the list, every one of those other elements can be paired with a copy, and `m - (n - m) = 2m - n` copies are left over. That leftover is the answer.

If `m` is at most half, nothing forces a leftover. Pair the elements off any way that avoids pairing equal values, and only one element is left when `n` is odd. So the answer is `n % 2`.

On the first example, `[1, 1, 1, 5]`, the longest run is three 1s, so `m = 3` and `n = 4`. Since `2 * 3 > 4`, the answer is `2 * 3 - 4 = 2`. The one 5 can pair with one 1, and two 1s remain.

The scan visits each element once: O(n) time and O(1) space.
