## Pattern

A sweep line over the bottom and top edges, with a segment tree that keeps the covered width of the line up to date.

## Key insight

Between two neighbouring edges the covered width is fixed, so the area below the line grows at a steady rate. Find the band where half is reached, and one division gives the height. From band to band only a few squares change, so update the width instead of rebuilding it.

## Questions that lead there

1. Show `question`. What goes wrong if you just add up the areas of the three squares?
2. Show `cuts`, only the squares. Move a level line up from the ground. When does its covered width change? Then show the cuts.
3. Can a square cross only half of a band's height? Now show the band.
4. So which two numbers give a band's area? Show `bands`, then step through it.
5. How would you get the covered width of one band? Show `join`, and step to the band with a gap. Why is the old block finished there?
6. You know the total. How do you find the band the line is in? Show `climb`, and stop before the last step.
7. Some area is still missing, and you know the width here. How far up do you go? Step once more.
8. What if half is reached exactly, and the next band is empty? Which height do we return?
9. There can be almost 100,000 bands. What do we do again and again for each one? What really changes between two bands?
10. Show `sweep` at the start. What does a leaf stand for? What does the top node tell us?
11. Step through it. When the first square ends, why doesn't its whole stretch become uncovered?

## Traps

- **Counting shared width twice.** Ask how wide the line's covered part is where two squares overlap. Let them run `overlap-tall-wide`.
- **Measuring from the leftmost start to the rightmost end.** That counts the gaps too. Let them run `random-five`.
- **Taking the new span's end, not the further one.** Ask what happens when a short span lies inside the block. Let them run `mixed-five`.
- **Going on until the area below is more than half.** Ask what happens when the next band is empty. Let them run `far-apart-pair`.
- **Marking a node covered or not, with no count.** Two squares can be placed on the same node. When one ends, the other is still there. Let them run `random-five`.
- **Multiplying in 32 bits.** Ask how large one band can be. In a language with fixed-size integers, let them run `largest-side`.

## Prerequisites

- Merging overlapping intervals after sorting them by where they start.
- A binary tree stored in an array, where the children of node v are nodes 2v and 2v + 1.
- Replacing large coordinates by their place in sorted order.
