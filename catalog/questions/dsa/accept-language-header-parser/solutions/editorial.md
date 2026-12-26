## Keep the weighted entries and sort them by weight

Reading the header is easy. The care goes into the rules it doesn't spell out: a missing weight, a zero weight, and two equal weights.

### Read the entries

Cut the header at the commas and trim the spaces. If an entry has a semicolon, the tag is before it and the weight is after `q=`. If it has none, the whole entry is the tag and the weight is 1. The picture below reads the first example.

<figure data-figure="read-entries"></figure>

Turn the weight into a number. As text, `1`, `1.0` and `1.000` all look different, yet they are one weight.

An entry with weight 0 is dropped as soon as it is read. If every entry is dropped, the answer is an empty list.

### The simple way to order them

Look through the kept entries for the highest weight, and take the first one that has it. Then look through what is left, and repeat.

This is correct, but each tag in the answer costs another look through the list. For 4,000 entries that is about 8 million looks. Twice as many entries would cost four times as much.

### Sort once

Every weight is known before any ordering starts. So we don't need to search again for each tag: one sort, highest weight first, does it all. For 4,000 entries that is about 48,000 comparisons.

The picture below runs the second example. Watch `de` and `fr`, which have equal weights.

<figure data-figure="one-sort"></figure>

A sort that keeps equal items in the order they came is called a stable sort. We add entries in header order, so a stable sort keeps ties in header order.

Python's `sort` is stable, even with `reverse=True`. So are `List.sort` in Java and `sort` in modern JavaScript. In C++, use `stable_sort`, because plain `sort` makes no promise about ties.

### Why not sort the other way and reverse?

Sorting from the lowest weight and then reversing looks like the same thing. It is not, as soon as two weights are equal.

<figure data-figure="reverse"></figure>

With no ties the two ways agree, so a test without ties never shows the bug. The test `all-equal-weights` does: it expects `en, fr, de`, and reversing gives `de, fr, en`.

### Why it is correct

Take any two kept entries. If their weights differ, the sort puts the higher one first. If they are equal, the sort leaves them in header order. Those are the only two rules, so every pair is right, and so is the whole list. Dropped entries never reach the sort, so they can't appear.

### Cost

Let `n` be the number of entries, and take each tag as short. Reading looks at each character a fixed number of times, which is O(n). Sorting takes O(n log n) comparisons, so the time is O(n log n). The kept entries and the answer take O(n) space. A very long tag adds only the time and space to read and store it.
