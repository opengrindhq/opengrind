## Use up the elements one at a time

The short form hides how long the sequence is. Five hundred pairs can stand for hundreds of billions of elements. So we can't write the sequence out, but we can still walk it.

Keep the pairs, each with a count of the elements it has left. A call takes one element from the first pair that still has any, and remembers its value. It repeats until it has taken `n` elements or no pair remains.

The picture below walks the first example. The elements of a pair are all equal, so it doesn't matter which of them we cross out first.

<figure data-figure="element-steps"></figure>

This is correct, because it does exactly what the question says. But every element costs a step, so a call takes O(n) time. With `n` up to a billion and a thousand calls, that is far too slow.

The copy of the pairs takes O(p) space for `p` pairs.

## Skip whole pairs at once

Taking two 7s one by one told us nothing new. We already knew the pair had 2 left, and the call wanted 3. The call couldn't end there.

So comparing two numbers is enough: how many the call still wants, and how many the pair has left.

- **The pair has fewer than the call wants.** The whole pair is used up. Take its count off the request and go to the next pair.
- **The pair has enough.** The last element of the call is in this pair. Take what is wanted from its count and return its value.

Between calls, the object keeps only the index of its pair and the number left in it.

The picture below runs this on the same calls. Watch the two 7s go in a single step.

<figure data-figure="whole-pairs"></figure>

The third pair would take one step even if its count were a billion. A pair with a count of zero needs no special case: zero is always fewer than the call wants, so the call passes it.

### Why the answer is right

A pair is passed only when all its elements belong to this call and the call needs more. So no element is missed or counted twice. The call stops in the first pair that covers what is still wanted, which is where its last element sits. If the pairs run out first, there weren't enough elements, so the answer is `-1`.

### The exact fit

What if the pair has exactly as many as the call wants? The call ends on that pair's last element, so it must return that pair's value. Moving on first is the common bug. The picture below shows it on the pairs `[3, 8, 2, 5]`.

<figure data-figure="exact-end-trap"></figure>

So the loop moves on only when the pair has **fewer** than the call wants. The used-up pair stays current until the next call, which passes it like any empty pair.

### Cost

One call may pass many pairs, but the index never goes back. Each pair is passed at most once over all the calls. So `q` calls over `p` pairs take O(p + q) time together. Spread over the calls and the pairs, that is O(1) amortised per call.

Beyond the encoding itself, the object stores two numbers, so the extra space is O(1).
