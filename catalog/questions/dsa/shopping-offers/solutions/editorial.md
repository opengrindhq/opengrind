## Try every bundle, no memory

A bundle that saves money now can use up pieces that a better bundle needed. In the first example, you need 2 of item 0 and 3 of item 1. The bundle `[2, 1, 5]` saves 5 and the bundle `[0, 3, 6]` saves 6. You can't use both, because together they hold 4 of item 1.

So no bundle is safe to pick first, and we try them all. Start with the price of buying everything one piece at a time. Then take each bundle that fits. Its total is the bundle's price plus the least cost of the pieces still needed. That second part is the same question for a smaller basket. Keep the smallest total.

A bundle fits only if the basket still needs every piece in it. That check alone keeps the rule against extra pieces.

Step through the picture, which fills a basket of 2 and 5. The purple basket is being priced, and the blue one is what a bundle leaves. Watch for the two orange boxes near the end.

<figure data-figure="tries"></figure>

This is correct, because every order of bundles gets tried, and so does stopping to buy the rest singly. It is also the problem. Taking bundle 11 then bundle 9 leaves the same basket as 9 then 11, so that basket is solved twice.

With `k` bundles, `n` kinds of item and at most `d` bundles in one plan, the time is O(kᵈ · k · n). Space is O(n · d) for the calls in progress. A plan can use dozens of bundles, so this is far too slow.

## Cache the cheapest total for each basket of needs

What is still needed is all that matters, not what you bought to get there. So price each basket once and keep the answer in a cache, a map from basket to least total. Remembering a function's answers like this is called memoization.

The next picture runs the same basket. It has a box for every basket that could come up. Each arrow adds a bundle's price to the box of the smaller basket.

<figure data-figure="boxes"></figure>

Watch the step that comes back to 1 and 1. Its box already says 10, so nothing is tried under it. That is safe, because the cost of finishing doesn't depend on what was bought before. Here it saves one call. In the test `large-deep-basket` there are 20,328 different baskets, and the plain search would make over 10¹⁷ calls.

### Why nothing is missed

The search still tries every bundle that fits from every basket it reaches. The cache only skips a question it has answered in full. Each bundle holds at least one piece, so baskets only shrink and the search ends.

### Traps

Always taking the biggest saving fails. With pieces at 8, bundles `[2, 9]` and `[1, 4]`, and 2 pieces needed, it pays 9. Two of the small bundle cost 8.

Using each bundle once fails too. With pieces at 3, the bundle `[2, 4]` and 4 pieces needed, buying it twice costs 8. Once gives 10.

The cache key must hold every item's count, and it must be a value that can be a key. In Python, use a tuple, not a list.

### Cost

Item `i` can still need anything from 0 to `needs[i]` pieces. So there are at most `(needs[0] + 1) × (needs[1] + 1) × …` baskets. Call the number reached `S`. Each one checks `k` bundles against `n` kinds of item.

That is O(S · k · n) time and O(S · n) space for the cache. The picture has 18 boxes and fills only 6.
