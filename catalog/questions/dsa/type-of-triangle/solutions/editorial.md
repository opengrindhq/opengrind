## Check the three sides, then count the lengths

Three equal numbers sound like an equilateral triangle, and two equal numbers like an isosceles one. The hard part comes before the name: some sets of three sides make no triangle at all.

The first idea is to look only for equal sides. On `[9, 4, 4]` it finds two and says `"isosceles"`. But try to draw that triangle.

### When three sides can meet

Lay the longest side flat and join a shorter side to each end. The picture below does this for three sets of sides. Watch whether the shorter two can meet.

<figure data-figure="can-they-meet"></figure>

The shorter two make a triangle only when together they are longer than the longest side. If they match it exactly, all three lie on one flat line. That is no triangle.

The sides come in any order, so we don't know which one is the longest. We don't need to find it. We ask the same thing of every side: is it shorter than the other two together?

### The three checks

The code adds up all three sides once. For each side, the total minus that side is the length of the other two. The picture below runs this on `[5, 5, 8]`. Watch the other two reach further each time.

<figure data-figure="three-checks"></figure>

Once all three checks pass, a count gives the name. One different length is `"equilateral"`, two is `"isosceles"` and three is `"scalene"`. The code counts with a set in Python, and compares the sides directly in the other languages.

### Why all three checks

Now run `[2, 4, 9]`. Watch the first two checks pass.

<figure data-figure="one-check-fails"></figure>

A side that is not the longest always passes, because the longest side is one of the other two. So the longest side's check is the only one that can fail. It decides whether the shorter two can meet.

The longest side can be in any place. Code that checks only the third side gets `[100, 1, 1]` wrong, because there the longest side comes first. The test `first-two-trap` catches this. Checking all three sides never misses the longest.

So the answer is `"none"` exactly when no triangle exists. Every other input is a real triangle, and the count names it.

### Why a tie fails

The code returns `"none"` when the other two are shorter than the side or exactly equal to it, so the comparison is `<=`. With `<`, the sides 1, 2 and 3 would pass and be called `"scalene"`. They lie on a flat line. The test `flat-line` catches this.

### Cost

There are always three sides, so there are at most three checks and one count. That is O(1) time and O(1) space.

You could also sort the sides and check only the last one. That is correct too, but it saves nothing here: sorting three numbers takes about as many steps as the checks.
