## Try piece counts one at a time

Cutting a number makes smaller pieces, and those pieces may upset the number before them. So where do you start?

Start at the end. The last number has nothing after it, so it never needs a cut. It sets a limit for the number before it: no piece of that number may be larger.

Now walk left, carrying the limit. A number at or under the limit stays whole and becomes the new limit. A larger number must be cut until every piece fits.

Each operation adds one piece, so `parts` pieces cost `parts - 1` operations. We want as few pieces as possible.

The simplest way to find that count is to try 1 piece, then 2, then 3. Each time, cut the number as evenly as you can and check its largest piece. The picture below does this for the 10 in the second example. Watch the largest piece shrink until it fits.

<figure data-figure="try-counts"></figure>

This is correct, but it can be very slow. In `big-drop`, a number of one billion sits before a 1, so the loop tries a billion counts. That is O(n × max value) time in the worst case, and O(1) space.

## Split from the right with a ceiling

We don't need to search for the count. Pieces of at most `limit` can add up to `x` only if there are at least `x / limit` of them. Round that up, and you have the fewest pieces. Rounding a division up is called ceiling division.

The count is settled, but the sizes are not. The picture below cuts the same number in two ways. Watch what each way costs the number on its left.

<figure data-figure="even-cut"></figure>

An even cut makes the smallest piece as large as it can be: `x / parts`, rounded down. That piece touches the next number on the left, so it is the new limit.

The picture below runs the whole walk on the fourth example. Read it from the bottom line up, and follow the green limit.

<figure data-figure="walk"></figure>

Taking the best local choice at each step like this is called a greedy algorithm.

### Why nothing is missed

A larger limit never costs the left side more, because every cut that fits a smaller limit also fits a larger one. The even cut gives the largest limit for the fewest pieces.

Could an extra piece now save work later? No. More pieces of the same number can only make its smallest piece smaller or leave it the same. So we would pay more now and gain nothing.

### Traps

Rounding the count down leaves a piece that is too large. On `floor-trap`, `[4, 5, 3]`, the 5 gets one piece under a limit of 3, and the answer comes out as 0 instead of 2.

Another slip is keeping the whole number as the limit after a cut. On `keep-trap`, `[7, 9, 3]`, the 9 becomes three 3s. The 7 must fit under 3, not 9. That slip returns 2 instead of 4.

The total can pass what 32 bits hold. In `overflow-sum` it is almost 3 billion. Use a 64-bit total in C++ and Java.

### Cost

Each number takes one division to count its pieces and one to size the smallest. That is O(n) time. Only the limit and the total are kept, so space is O(1).
