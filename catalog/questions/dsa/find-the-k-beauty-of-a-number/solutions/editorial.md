## Test each piece of k digits

Every piece has to be found and tested once. That part is short. The hard part is at the edges: a piece that reads as zero, a piece that starts with 0, and the last piece.

One slow way starts from the divisors. Try every number from 1 to `num`, and keep those that divide it. Then count the places where each one appears as a piece, with zeros in front to make `k` digits. For a `num` of one billion, that is a billion divisions. Nearly all of them test numbers that aren't in `num` at all.

So start from the pieces instead. Write `num` as text and call its number of digits `d`. A piece can start at position 0, 1, and so on, up to `d - k`. That gives `d - k + 1` pieces. With at most ten digits, there are never more than ten.

One division settles each piece. Read its `k` digits as a number. If `num % piece` is 0, the piece divides `num` evenly, so add one to the count.

The picture below runs this on 1212 with `k = 2`. Watch the blue piece move one place to the right in each row.

<figure data-figure="each-piece"></figure>

### Why it's correct

The loop visits every start from 0 to `d - k`, and each start has exactly one piece. So no piece is missed, and none is tested twice. The count goes up only when a piece passes the question's own test.

The same number at two positions is two pieces. That is why 12 counts twice in 1212.

When `k` equals `d`, the only piece is `num` itself. It always divides itself, so the answer is 1.

### Zeros

A 0 at the front of a piece changes nothing. The piece `05` is the number 5, and turning text into a number drops the 0 for us. The picture below runs the same code on 3050, where 5 counts.

<figure data-figure="leading-zero"></figure>

A piece made only of zeros is different. It reads as 0, and `num % 0` has no answer. In Python it stops the program with an error. So the code checks for zero before it divides, as the next picture shows on 100.

<figure data-figure="zero-piece"></figure>

### The last piece

The last start is `d - k`, and the loop must include it. The picture below shows a loop that stops just before it, on 2222 with `k = 1`. It returns 3, but the answer is 4.

<figure data-figure="stops-early"></figure>

### Cost

There are `d - k + 1` pieces, and reading each one takes `k` digits. That is O(d × k) time. With ten digits it is at most 30 digit reads, when `k` is 5 or 6. The text of `num` takes O(d) space.

Moving `k` neighbouring digits along one place at a time is called a sliding window. Often the next piece is worked out from the last one: here, drop the first digit and add the next. That would bring the reads down to O(d). With at most ten digits it saves almost nothing, so reading each piece again is the simpler choice.
