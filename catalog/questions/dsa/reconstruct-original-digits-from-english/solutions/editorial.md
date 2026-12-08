## Count the letters, then read the digits

Count how many times each letter appears in `s`. Five of the digit words each have a letter that no other word uses:

- zero has z, two has w, four has u, six has x and eight has g.

So those five counts can be read directly. The other five digits share their letters with those words, so the shared letters come out first:

- one: the count of o, minus zero, two and four, which each also have an o.
- three: the count of h, minus eight, which also has an h.
- five: the count of f, minus four, which also has an f.
- seven: the count of s, minus six, which also has an s.
- nine: the count of i, minus five, six and eight, which each also have an i.

Then write each digit as many times as its count, from zero to nine. The result is already in ascending order.

Walk through `threefourzero`. The letters give z = 1, u = 1, o = 2, h = 1 and f = 1. So zero = 1 and four = 1. One is 2 - 1 - 0 - 1 = 0. Three is 1 - 0 = 1. Five is 1 - 1 = 0. The digits are 0, 3 and 4, so the answer is `034`.

One pass over the string builds the counts, then ten fixed steps follow. That is O(n) time and O(1) space, since only a fixed set of letters and digits is counted.
