## Check, add up and paint each patch

A pixel can sit in up to nine patches. Some are smooth, some are not, and each smooth one has its own level. So a pixel's result can't be worked out from its neighbours alone.

Turn it around. Take the patches one at a time and let each smooth patch tell its nine pixels its level. A pixel then needs only two numbers: the total of the levels it was given, and how many there were.

For each patch, compare its twelve pairs of neighbours. If every pair is within the threshold, add up the nine intensities, divide by 9 and round down. Add that level to nine totals, and 1 to nine counts.

The picture below runs this on the last example. Watch how the totals and counts build up where smooth patches overlap.

<figure data-figure="every-patch"></figure>

It is correct, because it does what the question says. A 500 by 500 picture has 248,004 patches, and each takes about 40 small steps. That is O(mn) time and O(mn) space, and it finishes.

But the same work is done again and again. Neighbouring patches share most of their pairs and pixels, and the same level is written nine times. If a patch were 100 pixels wide, each one would cost tens of thousands of steps.

## Mark smooth patches with corner updates and sweep once

A patch asks for three things: a check, a sum and a write. Each covers a whole rectangle. If we prepare a few grids first, each takes four steps.

### The check

Compare every pair of neighbours once and remember which are too far apart. Then put the pairs in groups of three. A patch is made of exactly four such groups, so it takes four lookups.

<figure data-figure="pair-groups"></figure>

### The sum

Build a grid where each cell holds the sum of every pixel above it and to its left. These are 2D prefix sums. For a patch, start from the sum that ends at the patch's bottom-right pixel. Take off what lies above the patch and what lies to its left. The part in both was taken off twice, so add it back once.

<figure data-figure="patch-total"></figure>

### The write

We want to add a level to nine pixels without visiting them. So write marks instead, and let a mark count for its own cell and everything below it, right of it, or both. The picture below does this for the first example, which is a single patch of level 5.

<figure data-figure="corner-marks"></figure>

A grid of marks like this is a 2D difference array. A patch can end in the last row or column, so the grid has a spare row and a spare column. Every smooth patch adds its four marks to the same grid. A second grid takes marks of 1 in the same places, for the counts.

### The sweep

Now add up the marks, once. A pixel's total is the total of the pixel above it, plus the marks so far in its own row. The total above already holds every mark from the rows before.

<figure data-figure="sweep"></figure>

The counts come out the same way. Then each pixel divides, or keeps its own intensity.

<figure data-figure="average"></figure>

### Why it's correct

Inside a patch, only its first mark counts. Right of it or below it, one plus and one minus cancel. Past both edges, two of each cancel. Above it or left of it, none of its marks count. So a pixel's total holds exactly the levels of the smooth patches that contain it.

### Round down twice

Each level is rounded down before the levels are averaged. In the last example, the patches over row 1, column 1 add up to 80, 88 and 110. Their levels are 8, 9 and 12, which give 29 over 3, so 9. Keeping the exact averages would give 10. The test `two-patches-round` catches the same slip.

### Cost

Each pair, patch and pixel takes a fixed number of steps, so the time is O(mn). The extra grids take O(mn) space. The first approach has the same O(mn) here, because nine is a fixed number. The gain would show with larger patches: the sum and the write stay at four steps at any size. The check wouldn't, because a wider patch has more groups. There, count the pairs that are too far apart with prefix sums too, and the check also takes a few steps at any size.
