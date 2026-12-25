## Try each split

Two numbers that add to `n` are easy to find. The hard part is that either one may contain a zero digit, and you can't see that from its size.

Call a pair `a` and `b` with `a + b = n` a split. The simplest plan is brute force: start with `a = 1` and `b = n - 1`, and read the digits of both parts. If either part has a zero digit, move `a` up by one and check again. Return the first split where both parts are zero-free.

There are `n - 1` splits, so this looks slow. It rarely is, because the search stops at the first split that works. No smarter method is needed here.

The picture below runs the search on `909`. Watch which part holds the zero, because it is not always `b`.

<figure data-figure="next-split"></figure>

At `a = 10`, `b` is 899, which is zero-free. The zero is in `a`. Code that reads only `b` returns 10 and 899, and fails the test `nines-block`.

### Why it is correct

The code returns a split only after reading both parts, so a returned split is always valid. The loop goes through every `a` from 1 to `n - 1`, so it can't step over a split that works. One question is left: does every `n` have one?

It does. The next picture builds one for `101`, column by column. The code never does this. It only shows that there is something to find.

<figure data-figure="always-one"></figure>

The same steps work for any `n` from 2 up:

- In every column but the leftmost, two digits from 1 to 9 can make any sum from 2 to 11. For 2 to 10, use 1 and the rest. For 11, use 2 and 9. Those ten sums end in ten different digits, so one of them always fits, with or without a carry.
- In the leftmost column, subtract the carry from the digit of `n`. If 0 is left, both parts end. If 1 is left, only one part gets a digit. If more is left, use 1 and the rest.

### Why one fixed split fails

It is tempting to skip the search and return the same kind of split every time. The next picture shows two such rules, on `101` and on `20`.

<figure data-figure="fixed-splits"></figure>

Reading only the last digit is another near-miss. For `102` it accepts 1 and 101, but 101 has a zero in the middle. The test `middle-zero` catches it.

### Cost

Reading a number's digits takes O(log n) time, one step per digit. There are at most `n - 1` splits, so the time is at most O(n log n).

Real runs are far shorter. For every `n` up to 10,000, the search stops within 112 splits, and for most of them the first split works.

The digits of the two parts are held as text. Each part has at most four digits here, so the extra space is constant: O(1).
