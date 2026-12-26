## Measure every pair

A distance only counts when the two colours differ. The widest pair is easy to name, but its colours may match, and then the answer hides further in.

The simplest way is to check every pair. If the two colours differ, measure the distance, and keep the greatest.

The picture below runs this on the first example, one left house at a time. The grid has a cell for every pair: the row is the left house, the column the right one. Watch the green cells, the furthest partner found in each row.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. With `n` houses there are about n²/2 pairs, so this takes O(n²) time and O(1) space. That is fine for 100 houses, about 5,000 pairs. But most of those pairs are too close together to win.

## Compare with the two ends

Start with the two end houses. If their colours differ, no pair is wider, and that distance is the answer.

If they match, take any two houses in the middle whose colours differ. They can't both have the colour of the ends. So at least one of them differs from both end houses. Keep that house, and swap its partner for the end on the partner's side.

<figure data-figure="reach-an-end"></figure>

The new pair still has two colours, and it is at least as wide. So **some widest pair always includes an end house**. We only need the furthest partner of the first house and the furthest partner of the last house.

To find the first house's partner, look from the far end inward. The first house of another colour is the furthest one, so stop there. Then do the same from the other side. The larger of the two distances is the answer.

The picture below steps through both looks on the first example. Watch what happens to the blank cells when a partner is found.

<figure data-figure="from-both-ends"></figure>

House 0 finds a partner 2 away, and the last house finds one 3 away. The answer is 3. Every pair (`i`, `j`) in the grid was measured, was too close to win, or had matching colours.

### Why both looks are needed

It is tempting to look from the first house only. In `far-from-first` the colours are three 4s, three 9s, then four 4s. House 0 finds house 5, at distance 5. But houses 3 and 9 are 6 apart, and only the look from the last house finds them.

It is also tempting to return `n - 2` whenever the ends match. That needs a house of another colour right beside an end. In `lone-middle-house` there are eight houses and the only 9 is at house 3. The shortcut says 6, but the answer is 4.

### Cost

Each look passes a house at most once, so this takes O(n) time. When a partner is near the far end, it stops early. It stores only a few numbers, so it takes O(1) space.
