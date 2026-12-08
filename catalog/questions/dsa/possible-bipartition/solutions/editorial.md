## Try every split

Each person goes in group A or group B, so there are 2ⁿ splits. Check each one against the dislike pairs, and return `true` if one of them keeps every dislike pair apart. This is correct, but the number of splits doubles with every person. It is O(2ⁿ × m) time, and it is only usable for a handful of people.

## Colour people with a walk over the dislikes

Think of each person as a point, and each dislike as a line joining two points. Put the two groups as two colours. A split works exactly when every line joins two different colours.

Within one set of people linked by lines, the colour of one person decides the colour of everyone else in the set: each line flips the colour. So for each set, pick a start, give it colour 0, and walk outward. Every newly reached person gets the opposite colour of the person who reached them. If a line ever joins two people who already share a colour, no split exists.

Take `n = 4` with dislikes `[[1, 2], [2, 4], [3, 4]]`. Start at person 1 with colour 0. Person 2 is reached and gets colour 1. Person 4 is reached from 2 and gets colour 0. Person 3 is reached from 4 and gets colour 1. The line 3–4 joins colours 1 and 0, so it is fine. The answer is `true`.

Each person is visited once and each dislike is looked at twice, so this takes O(n + m) time and O(n + m) space.
