## Filter, then pick the next one each time

Two things are asked at once: which restaurants to keep, and in what order. The mistakes hide at the edges: a price exactly on the limit, a `vegan_friendly` of `0`, two equal ratings. Take the two jobs one at a time.

Whether a restaurant passes depends only on its own row. So one pass is enough to filter. The picture below checks the fourth example, one restaurant at a step. Watch restaurants 31 and 32, which sit exactly on a limit.

<figure data-figure="filters"></figure>

The vegan filter needs care. When `vegan_friendly` is `1`, only a `vegan` value of `1` passes. When it is `0`, there is no vegan filter, so both values pass. It never means "only the ones that are not vegan-friendly".

Now put the kept restaurants in order. The first id is the best one: the highest rating, and the higher id on a tie. So look through them all, take the best, set it aside, and repeat on the rest.

<figure data-figure="pick-the-next"></figure>

This is correct, because each pick is the best of all that are left. But it looks at the same restaurants again and again. With 10,000 restaurants kept, that is about 50 million looks. With `n` restaurants, picking takes O(n²) time. The kept restaurants take O(n) space.

## Filter, then sort by rating and id

The rule for the order can compare any two restaurants: the higher rating goes first, and on equal ratings the higher id does. All ids are different, so one of the two always wins. That is all a sort needs, and a sort does not start over for every place.

So keep the same filter, and sort the kept restaurants once with that rule. This is called sorting by two keys: the rating is the first key, and the id is the second. The second key is read only when the first is equal.

The picture below reads the sorted restaurants one by one. Watch the last step, where the rating alone cannot decide.

<figure data-figure="sort-once"></figure>

In Python, the key `(-rating, -id)` does this. Python sorts from low to high, so the minus signs put the high values first. The other languages give the sort a function that compares two restaurants by the same rule.

### Why it's correct

The filter keeps a restaurant exactly when all its limits hold. The sort then puts every pair of kept restaurants in the order the question asks for. No pair is left to chance.

Leaving out the id is the usual slip. Many sorts keep equal ratings in the order given. In test `tie-trap`, restaurants 3 and 5 are both rated 5, and 3 is given first. A sort on rating alone returns `[4, 3, 5]`, but the answer is `[4, 5, 3]`.

### Cost

Filtering looks at each restaurant once, which is O(n). Sorting takes O(n log n) when all of them are kept, so the total is O(n log n) time. The kept restaurants and the ids take O(n) space.
