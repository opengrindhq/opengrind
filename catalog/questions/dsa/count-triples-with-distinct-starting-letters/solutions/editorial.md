## Try every three names

Checking one triple is easy: look at three first letters. The trouble is how many triples there are.

Take positions `i < j < k`, so each triple comes up once. Count it when the three first letters are all different and all among c, a, k, e and s.

The picture below walks the fourth example, one triple at a time. Watch the two cells that turn green.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But 10,000 names make about 167 billion triples. That is O(n³) time and O(1) space, far too slow.

The two green cells show the waste. They differ only in cat and cow, and both begin with c. We did the same check twice.

## Count names per letter, then combine

The rules look only at first letters, so any c name can stand in for any other. That turns the question around: choose three letters first, then ask how many triples begin with them.

The picture below puts the same five names under their letters.

<figure data-figure="one-choice"></figure>

So one choice of letters gives a product of three counts. This is the multiplication rule of counting: one pick from each group, and the groups don't affect each other.

### Count first

Now we need five counts, one for each letter. One pass over the names finds them. The picture below runs it on the first example.

<figure data-figure="count-names"></figure>

A name with another first letter changes no count. Neither does an empty name, but check that it is empty before reading its first letter.

### Then add up the choices

There are only ten ways to choose three of five letters. Three loops with `i < j < k` go through them. Each step below multiplies three counts and adds the product to the total.

<figure data-figure="combine"></figure>

### Why nothing is missed

Every triple that counts has exactly three first letters. So it belongs to one of the ten choices, and only one. The product for that choice counts it once.

Two slips are common. Reading the first letter of an empty name crashes in some languages, as `empty-name-trap` shows. And the total can be large: 2,000 names under each letter give 80 billion triples. Use a 64-bit integer in C++ and Java.

### Cost

Counting looks at each name once, and only at its first letter. The ten products take the same time however long the list is. So this is O(n) time. Five counts are stored, which is O(1) space.
