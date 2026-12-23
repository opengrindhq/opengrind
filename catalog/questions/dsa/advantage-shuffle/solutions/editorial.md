## Scan for the smallest winner

Some numbers can't win anywhere, and some opponents can't be beaten. The hard part is deciding which number to give up, and where.

Start with a careful rule. Go through the opponents in `nums2` from the weakest up. For each one, use the smallest number that beats it. If none does, give it the smallest number left.

The picture below walks the fourth example. Each step looks along the numbers left, until one is bigger than the opponent.

<figure data-figure="scan"></figure>

This is correct. The smallest number that wins keeps every larger one for a stronger opponent. An opponent that nothing can beat is lost whatever we do.

But the scan starts again for every opponent. In the worst case it looks at every number left each time, which is O(n²) time for `n` numbers. The list of unused numbers takes O(n) space. For 100,000 positions that is billions of looks, which is too slow.

## Sort, then match the strongest opponents first

Sorting both lists and pairing them in order needs no scan. It also goes wrong. Watch how many pairs turn green.

<figure data-figure="by-rank"></figure>

The smallest number can't win anywhere, yet it took the weakest opponent. That pushed the others up against opponents they just miss. It should have been spent on an opponent we were going to lose to anyway.

To find those opponents, start from the strongest. Compare it with the largest number left:

- **The largest number can't beat it.** Then no number can, and the position is lost. Spend the smallest number there.
- **The largest number beats it.** Then use it there.

The picture below runs this on the same example. Only the largest number is ever compared, so each opponent takes one look. The blue band is as high as the opponent, so a column wins when it rises above the band.

<figure data-figure="strongest-first"></figure>

In the code, `lo` and `hi` mark the smallest and largest unused numbers in the sorted list. Moving two positions toward each other like this is called two pointers. Choosing the best move at each step, and never undoing it, makes it a greedy algorithm.

### Why nothing is missed

A lost position gives no win, whichever number goes there. The smallest number is the cheapest to give up, because a larger number beats everything it could beat.

When the largest number can win, it can win against any opponent left. Suppose a best arrangement puts it somewhere else. Swap it with the number facing the strongest opponent. The strongest position is now a win. At worst, the other position turns into a loss, so the count is no lower.

The order matters too. Take the opponents as they are given, with `nums1 = [1, 2]` and `nums2 = [0, 1]`. The 2 goes to the 0, and the 1 is left with a tie. Starting from the strongest opponent wins both.

A tie must count as a loss. With `nums1 = [5, 1]` and `nums2 = [5, 4]`, spending the 5 on the tie wins nothing. Kept back, it beats the 4.

### Cost

Sorting the numbers and the positions takes O(n log n) time. The walk after that is O(n), because each step uses one number. The sorted numbers, the order of the positions and the answer take O(n) space.
