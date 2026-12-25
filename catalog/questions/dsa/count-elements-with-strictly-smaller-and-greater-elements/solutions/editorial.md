## Compare each entry with the whole list

An entry counts when the list holds a smaller value and a greater one. Those two values can be anywhere, so looking at the entries next to it is not enough.

The direct way is to search. Take an entry `x` and compare it with every value in the list. If we find a smaller value and a greater one, count `x`. Then do the same for the next entry.

The picture below runs this on the first example, `[4, 4, 9, 1, 6]`.

<figure data-figure="whole-list"></figure>

This is correct, because it checks exactly what the question asks. For `n` entries it searches the whole list `n` times, so the time is O(n²). With at most 100 entries that is quick. It needs O(1) space.

Now step through it again and look only at the bottom row. Whenever any value is blue, the 1 is blue. Whenever any value is orange, the 9 is orange. The other values never change the result.

## Test each entry against two values

**If any value is smaller than `x`, the lowest value is smaller than `x` too.** The same holds for the highest value and greater ones. So two comparisons can replace a whole search.

First find those two values. Go through the list once and keep the lowest and the highest value so far.

<figure data-figure="two-lines"></figure>

Then go through the list again. An entry counts when `lowest < x < highest`. In the picture, watch where each bar ends: between the lines, or on one of them.

<figure data-figure="between"></figure>

### Why it's correct

Say `x` passes the test. Then `lowest` and `highest` are themselves the smaller and the greater value it needs.

Say `x` fails. No entry goes below `lowest` or above `highest`, so `x` equals one of them. Nothing is smaller than the lowest value, and nothing is greater than the highest. So `x` must not count, however many copies of it there are.

That also covers a list with one entry, and a list where all entries are equal. There `lowest` and `highest` are the same value, so nothing fits between them and the answer is 0.

### Where it goes wrong

It is tempting to say that all but two entries count. That fails when the lowest or the highest value repeats. The picture below shows it on the test `lowest-repeated`.

<figure data-figure="drop-two"></figure>

The same mistake hides in the comparison. With `<=` in place of `<`, copies of both values are counted, and `example-1` gives 5 where the answer is 3.

Another slip is to compare `x` only with its neighbours. On the test `typical-mix` that counts nothing at all, and the answer is 4.

<figure data-figure="next-door"></figure>

### Cost

One pass finds the two values and one more counts, so the time is O(n). We keep three numbers however long the list is, so the space is O(1).
