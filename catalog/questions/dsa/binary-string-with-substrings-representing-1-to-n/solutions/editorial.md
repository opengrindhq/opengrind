## Search for each number in turn

Any number from 1 to `n` could be the missing one, and `n` can be a billion.

The simplest way is to ask about each number by itself. Write it in binary and search `s` for that spelling. If a search fails, the answer is false. If none does, it is true.

The picture below runs this on `s = "11001"` with `n = 4`. Each row is one number, with the string copied beside it.

<figure data-figure="search-each"></figure>

This is correct, because it checks exactly what the question asks. It also stops sooner than `n` suggests. There are 1,024 numbers spelled with 11 characters, but a string of 1,000 characters has only 990 pieces that long. So one of those numbers is missing, and the search ends there.

In general, the search ends before it has tried 4 numbers for each character of `s`. Each search can compare up to `log n` characters at every place in `s`. If `s` has `m` characters, that is O(min(n, m) · m · log n) time, and O(log n) space for the spelling.

But look down the columns: the same characters are read again for every number.

## Collect the numbers the string spells

Turn the question around. Don't take a number and look for it in `s`. Take the pieces of `s` and see which numbers they spell.

Only some pieces are worth reading. The picture below goes through the starts, one row at a time. Watch what gets crossed out.

<figure data-figure="which-pieces"></figure>

A piece that starts with 0 is no spelling. A piece with more characters than `n` has in binary is too big, if it starts with 1. So each 1 in `s` starts only a few pieces: at most 30, even when `n` is a billion.

Those pieces are cheap to read as numbers. One more character doubles the number and adds the new bit. So from one start, each piece costs one small sum.

Put every number from 1 to `n` in a set, which keeps one copy of each. The next picture reads the same string, one character per step.

<figure data-figure="collect"></figure>

Six pieces spelled a number up to 4, but only four of the numbers are different. Those four are all there is from 1 to 4, so none is missing.

### Why the count is enough

The set holds only numbers from 1 to `n`, each once. There are exactly `n` of those. So the set has `n` numbers when every one is spelled, and fewer when one is missing. No spelling is skipped, because every spelling starts with a 1 and has no more characters than `n` has.

The count must be of different numbers. The picture below counts pieces instead, on `s = "1111"` with `n = 2`.

<figure data-figure="count-trap"></figure>

The zeros matter too. On `s = "0"` with `n = 1`, reading from the 0 puts the number 0 in the set. The set then has one number, and the check says true. The answer is false.

### Cost

Each of the `m` characters starts at most `log n` pieces, and each piece takes constant work. That is O(m · log n) time. The set holds at most one number per piece, so it takes O(m · log n) space.
