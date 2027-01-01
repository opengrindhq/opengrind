## Sort the string, then count each run

Counting one character is easy: read the string and add one each time you see it. But the string may hold dozens of different characters, mixed together, and the answer wants them in code order.

So put the characters in order first. A character code is the number a computer stores for a character: 84 for `T`, 116 for `t`. Sort the whole string by code, and equal characters end up side by side.

1. Sort every character of the string into a copy.
2. Start at the first box. Move right while the character stays the same. That stretch is one run.
3. If the run isn't spaces, list its character with the length of the run.
4. Start again just after the run, until the copy ends.

The picture below does this on `To Tattoo`. Each step takes one run. The run of spaces is skipped, and any other is listed.

<figure data-figure="runs"></figure>

It is correct, because a sorted copy holds every copy of a character in a single run. The runs also come in the order the answer wants.

Sorting `n` characters takes O(n log n) time, and the sorted copy takes O(n) space. Most of that work is wasted. The sort puts every repeated character in order, but the answer lists each one only once.

## Count, then sort the characters

Counting doesn't need any order. A character adds one to its own count, wherever it stands in the string.

So read the string once, and keep a count for each different character. Skip the spaces. In the picture, watch the second capital `T`: it makes no new box, it only raises the count.

<figure data-figure="counting"></figure>

The counts are right, but they stand in the order the characters were met. Now sort, and only the different characters. `To Tattoo` has four of them. Then list each one with its count.

<figure data-figure="listing"></figure>

A map from each item to how many times it came up is often called a frequency map. In code it is a hash map, which finds the count for a character in constant time on average.

### Why it is correct

Every character that isn't a space adds one to exactly one count. So each count ends as the number of times its character appears. The sorted list holds each counted character once, lowest code first, which is the order asked for.

### The trap: dictionary order

Alphabetical can sound like the order of a dictionary, where `Y` and `y` sit together. The next picture sorts that way on `Zz Yy`.

<figure data-figure="ignoring-case"></figure>

The counts are fine, but two entries land in the wrong places. By code, every capital comes before every small letter. Sort by the character itself and change nothing about its case.

### Cost

Reading the string takes O(n) time. Codes 33 to 126 leave at most 94 different characters to count, however long the string is. Sorting 94 items or fewer is a fixed amount of work, so the total is O(n). The counts also hold at most 94 entries, so the extra space is O(1).
