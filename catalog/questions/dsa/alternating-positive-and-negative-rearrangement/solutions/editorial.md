## Swap the right sign into each place

The two kinds can arrive in any mix, and one may outnumber the other. So the next value we need may be far away.

Start by deciding what each place needs. Let even places hold non-negative values and odd places hold negative ones. Then fill the places from the left. For each place, look right for the first value of the kind it needs, and swap it in.

The picture below runs this on the fourth example, `[-3, 4, 0, 9, 6, -8]`. Watch the bracket: it covers the values looked at to fill one place.

<figure data-figure="swap-in"></figure>

It is correct, because a filled place never changes again. When a search finds nothing, every value left is of the other kind. Those are the extras, and they already sit at the end.

The trouble is the search. If 50,000 non-negative values come first and 50,000 negative ones follow, each odd place has to look past thousands of values. That adds up to more than a billion looks. So this takes O(n²) time. It swaps within `arr`, so it needs only O(1) extra space.

## Split by sign, then alternate

The slow part was looking for the next value of a kind, again and again. One pass can answer all those searches at once: read each value and put it in the list for its sign. Zero goes with the non-negative values.

<figure data-figure="split"></figure>

With a list for each sign, the next value of a kind is simply the next one in its list. So take one from `nonneg`, then one from `neg`, and repeat. When either list is used up, add the rest of the other one at the end.

The picture below builds the answer. Watch what happens after `neg` runs out.

<figure data-figure="take-turns"></figure>

### Why it's correct

Each turn adds a non-negative value and then a negative one, so the signs alternate. The turns stop only when one list is used up. What is left is all of one kind, which is exactly what the task wants at the end. Every value went into one list and comes out once.

Two mistakes are easy to make:

- **Filing zero as negative.** The test `x > 0` does this. On `[0, 5, -3]` it gives `[5, 0, -3]`, where two non-negative values sit side by side.
- **Forgetting the extras.** On `[1, 2, 3, 4, 5, -6]` only one pair can be made. Stopping there returns two values instead of six.

### Cost

Each value is read once and added to the answer once, so this takes O(n) time. The two lists and the answer hold every value, so it takes O(n) extra space.
