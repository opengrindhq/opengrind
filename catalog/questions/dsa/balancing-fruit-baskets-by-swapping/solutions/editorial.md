## Try every way to pair the crossing fruits

A swap is easy to price. The hard part is knowing which fruits to swap, and with whom.

Start with who has to move. A swap never adds or removes a fruit, so both baskets together always hold the same costs. To be equal, each basket needs exactly half the copies of every cost. Any copies above half must cross to the other side.

The picture below counts one cost at a time on the last example.

<figure data-figure="who-crosses"></figure>

If a cost has an odd number of copies in all, it can't be halved. The answer is `-1`, whatever the other costs look like.

<figure data-figure="odd-copy"></figure>

Both baskets are the same size, so equal numbers of fruits cross each way. Each one leaving `basket1` can be paired with one leaving `basket2`. What does a pair cost?

Swapping the two directly costs the cheaper one. There is a second way, a round trip with the cheapest fruit in either basket. Watch the green fruit in the first example.

<figure data-figure="round-trip"></figure>

The cheapest fruit goes over and comes back, so nothing else changes. That takes two swaps, and each costs the cheapest fruit. So a pair `a` and `b` costs `min(a, b, 2 × cheapest)`.

Now try every way to pair the fruits, and keep the smallest total.

<figure data-figure="pairings"></figure>

With `k` fruits crossing each way there are `k!` pairings, and each takes `k` steps to price. Three fruits give 6 pairings, but fifteen give over a trillion. The space is O(n), for the counts and the crossing fruits.

## Pay for the cheaper half

Look at the pairings again. The bad ones put the 5 and the 6 in the same swap. A swap charges for its cheaper fruit only, so the low cost of the 6 was wasted.

So never pair two cheap fruits. Put all the crossing fruits, from both baskets, in one sorted list. Pair each fruit in the cheaper half with one in the dearer half. Then only the cheaper half is paid for, and no payment goes above `2 × cheapest`.

<figure data-figure="cheaper-half"></figure>

The code doesn't need to build the pairs. It sorts the list and adds up `min(cost, 2 × cheapest)` over the first half. It counts with one number for each cost, the difference between the baskets. Half of that difference is how many copies cross.

### Why it is correct

**The pairs always exist.** Say `s` fruits of the cheaper half leave `basket1`. Each side sends `k` fruits, so the other `k - s` cheap ones leave `basket2`. That leaves `s` dear fruits leaving `basket2`, one for each of the `s` cheap ones. The other side matches up the same way.

**Nothing is cheaper.** A direct swap settles two crossing fruits and pays for one of them. So `k` direct swaps pay for `k` different fruits, and the cheapest `k` are the least that can be. Any other swap settles one crossing fruit at most, so it takes two of them to replace a direct one. No swap costs less than the cheapest fruit, so those two cost at least `2 × cheapest`.

Look for the cheapest fruit in the whole of both baskets, not only among those that cross. On `[4, 1, 4]` and `[1, 3, 3]`, only a 4 and a 3 cross. The 1s stay, yet they bring the answer down from 3 to 2.

### Cost

Counting takes O(n) time and sorting the crossing fruits takes O(n log n), so the whole is O(n log n). The counts and the list take O(n) space. Use a 64-bit total: 50,000 payments of up to 10^9 each don't fit in 32 bits.
