## Count up until a string is missing

Most strings are free, but we don't know which. With 16 bits there are 65,536 possible strings, and the list holds only 16 of them.

The simplest way is to try strings in order. Put the given strings in a set, a collection that can tell us whether it holds a string. Then write 0, 1, 2 and so on in binary, padded with zeros to `n` characters. Return the first one the set doesn't hold.

How long can this take? Each candidate that is taken matches a different given string. There are only `n` given strings, so at most `n` candidates can be taken. Among the first `n + 1` candidates, at least one is free. This is the pigeonhole principle: more candidates than strings to match them, so one is left over.

The picture below runs this on the fourth example. Watch the given strings get used up, one for each miss.

<figure data-figure="count-up"></figure>

Here three candidates are taken, and `0011` is free.

Building or looking up one string takes `n` steps, and there are up to `n + 1` candidates. So this is O(n²) time. The set holds `n` strings of `n` characters, which is O(n²) space.

That is fast enough for `n` up to 16. But it searches, and it keeps every string. Can we write down a free string without searching?

## Flip the diagonal

Two strings are different as soon as they differ in one position. So one bit of the answer is enough to rule out one given string. The answer has `n` bits and there are `n` strings: one bit each.

Give position `i` of the answer to string `i`. Read bit `i` of string `i`, and write the opposite bit there. That string can no longer equal the answer.

The picture below runs this on the same example. Each step reads one bit, and those bits form the diagonal of the grid. Watch one whole string get crossed out at every step.

<figure data-figure="flip"></figure>

The bits read are 0, 1, 1 and 0, so the answer is `1001`. It isn't the string that counting found, and it doesn't have to be. Any free string is accepted.

This method is called Cantor's diagonal argument.

### Why it is always free

Take any given string, say string `i`. The answer has the opposite bit at position `i`, so the two are different. This holds for every string at once, because no two strings share a position. Writing one bit never undoes the work of another.

The flip is what matters. Copying the bits as they are gives `0110` on this example, and that is string 1 in the list. The test `two-diagonal-hit` catches the same mistake: `["10", "00"]` gives `10`, which is taken.

### Cost

One bit is read and one is written for each of the `n` strings, so this is O(n) time. The answer itself takes O(n) space, and nothing else grows with the input.
