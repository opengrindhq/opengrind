## Measure every pair

Each word may appear many times, and any two of those places could be the closest pair. In the fourth example there are three cats and two dogs.

The simplest way is to measure them all. List the positions of each word. Then take every cat with every dog, and keep the smallest gap.

The picture below does that. Each blank cell of the grid is one cat and one dog, and each step fills one cell.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. But suppose the list has 30,000 words, half of them cats and half dogs. That makes 225 million pairs. The time is O(n²), and the two lists of positions take O(n) space.

Look at the first cat. Another cat stands right after it, closer to both dogs. Measuring the first cat was wasted work.

## One pass with the most recent positions

Read the list from left to right. When you reach a dog, which cat behind it is nearest? Always the last one you passed. Every older cat is farther back.

So keep only two positions: the latest cat and the latest dog. When a new cat comes, it takes the old cat's place. The same goes for dogs. Then measure the gap between the two, once both have been seen.

In the picture below, watch the crosses. Each new cat or dog crosses out the older one, and with it the rest of that row of pairs. Three gaps are measured, and the other three pairs are never looked at.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

Take any cat and dog. One of them comes later in the list. When the pass reaches that later one, it measures the nearest partner behind it. If our pair used an older partner, its gap is bigger, so it can't be the answer.

This has to work both ways round. A cat can come after a dog, as it does at the end of the picture. Suppose you only measure when you reach a dog. Then that last pair is lost, and the answer comes out as 2 instead of 1. The test `order-trap` catches the same mistake.

The other near miss is to compare only the first cat with the first dog. Here that gives 3. The test `first-only-trap` catches it.

At a word that is neither, nothing changes. The code measures the same two positions again, which does no harm.

### Cost

Each word is read once. It is compared with the two given words, and those hold at most 10 letters. So the time is O(n). The pass keeps two positions and the best gap, however long the list is, so the space is O(1).
