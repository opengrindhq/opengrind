## Count copies and add the crossing values

One swap moves two values at once, and there are many ways to choose the pair. With `n` values in each array, one swap has n × n choices, and every further swap multiplies them again. Trying every sequence is hopeless, even for short arrays. So forget the swaps for a moment, and ask which copies have to change sides at all.

### Half the gap crosses

Take one value. Call the difference between its count in `a` and its count in `b` its gap. When a copy crosses from the fuller array to the other, one count drops and the other rises. The gap shrinks by two.

So exactly half the gap has to cross. The first table below follows the value 8 from the fourth example. The second takes the 3 from the second example, where the gap is odd.

<figure data-figure="half-crosses"></figure>

An odd gap can never reach 0, because every crossing changes it by two. If any value has one, the answer is -1.

### Partners don't change the cost

Now put the copies back into swaps. A swap costs `a[i] + b[j]`, so each copy it carries pays its own value.

**Each crossing copy costs its own value once, whichever swap carries it.** The picture below pairs the same six copies in two ways. Watch the totals.

<figure data-figure="any-partner"></figure>

### Add up the bill

That leaves a sum. Count every value: add one for each copy in `a`, and take one away for each copy in `b`. What is left for a value is its gap, with a minus sign when `b` has more.

Then visit each value once. If its gap is odd, return -1. Otherwise add half the gap times the value.

The picture below runs this on the fourth example. In the bill, a blue row is a value that `a` has more of, and an orange row one that `b` has more of. A grey row is an even match.

<figure data-figure="value-by-value"></figure>

### Why nothing is cheaper

Half of each gap has to cross at least once, and each crossing costs that copy's value. So no set of swaps can cost less than our sum.

The sum can also be reached. The arrays are equally long, so each side sends the same number of copies. Pair them in any order, and each one crosses exactly once. Any other swap only adds to the cost, since no value is negative.

A tempting mistake is to pay only the smaller value of each pair. On `a = [9, 9, 5, 5]` and `b = [3, 3, 1, 1]`, that gives 4. But a 9, a 5, a 3 and a 1 must all cross, and the answer is 18.

### Cost

Counting reads each of the `2n` values once, and there are at most `2n` different values to visit. That is O(n) time on average with a hash map. The map holds one count for each different value, so it takes O(n) space.

The total can pass 50 trillion, so it needs a 64-bit integer.
