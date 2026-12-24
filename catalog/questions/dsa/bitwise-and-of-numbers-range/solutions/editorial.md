## AND every number in the range

The rule is simple, but the range can be huge. Two numbers as input can stand for two billion numbers to AND.

Start with what the question says. Set `result` to `left`, then AND in each number up to `right`. The picture below runs this from 18 to 22. Watch `result`: a `1` can be lost, and it never comes back.

<figure data-figure="scan"></figure>

The answer is settled as soon as 20 is ANDed in. The loop can't know that, so it goes on to the end.

This is correct, because no number is skipped. It takes O(right - left) time and O(1) space. For a range such as 2 to 2,147,483,647, that is far too slow.

## Shift the ends together

A bit of the answer is `1` only if it is `1` in every number. So ask about each column of digits: is there a `0` anywhere in it?

Start with the last column. If `left` and `right` differ, the range holds at least two numbers in a row. Counting up by one always flips the last digit, so one of those two ends in `0`. The last column of the answer is `0`, and we never had to look at the numbers between.

Now drop that column by shifting both ends right by one bit. The rows that are left still count up from the new `left` to the new `right`, with some repeated. So the same question can be asked again. While the ends differ, the last column has a `0` in it.

When the ends are equal, every row between them is equal too. Those columns never change, so AND keeps them exactly as they are.

The picture below runs this on 18 to 22. Each step strikes out the column it drops.

<figure data-figure="drop-columns"></figure>

The shared value, 2, is only the front of the answer. The dropped columns are all `0`, so shift it left by the number of shifts: `10` becomes `10000`, which is 16.

This front part is the common prefix of the two ends in binary: the digits they share, read from the left, up to the first place they differ.

### Why the two ends alone are not enough

It is tempting to return `left & right`. Look at the column worth 2 in the picture. Both 18 and 22 have a `1` there, but 20 and 21 have a `0`. The ends agree, and the bit is still lost. On `left = 9`, `right = 15`, that mistake returns 9, but the answer is 8.

The other slip is to forget the shift back. On `left = 8`, `right = 13`, the ends meet at 1. The answer is 8.

### Cost

Each pass drops one binary digit from both ends. `right` has at most 31 digits, so there are at most 31 passes, however wide the range is. That is O(log right) time. Two numbers and a count are stored, so it is O(1) space.
