## Look back from each digit

Several digits may repeat, and we want the one that comes back first. So the order in which we check matters.

The simplest way is to read from the left. At each position, compare its digit with every digit before it. The first position that finds a copy holds the answer. If no position finds one, return -1.

The picture below runs this on the second example, `2413142`. Watch how the part we search grows.

<figure data-figure="look-back"></figure>

It is correct. Every position before the match was tried, and none of them had an earlier copy. So no repeat comes sooner.

But each look back starts over. Position 3 reads the same digits that position 2 just read, and one more. In a string of any characters, that adds up to O(n²) time.

## Scan once, remembering digits seen

Looking back answers one yes-or-no question: has this digit appeared before? We don't need to know where, or how often. So keep that answer ready for each digit, and we never have to look back.

There are only ten digits. Give each one a slot, and mark the slot when the digit is read:

1. Read the next digit.
2. If its slot is marked, return the digit.
3. If not, mark the slot and go on.
4. If the string ends, return -1.

The picture below runs this on the same string. Watch slot 1: it turns blue at position 2, and answers the question at position 4.

<figure data-figure="slots"></figure>

The collection of digits seen so far is a hash set: it adds an item, or tells whether it holds one, in constant time on average. With only ten possible items, an array of ten true-or-false values does the same job. The Python and JavaScript code uses a set, and the C++ and Java code uses the array.

### Why it is correct

When we read a digit, the marked slots are exactly the digits before it. So a marked slot means a repeat, and a plain one means a new digit. We stop at the first repeat we meet, so none comes earlier.

### The traps

- **Choosing the digit that starts first.** In `2332`, both digits repeat and 2 starts first. But the second 3 comes before the second 2, so the answer is 3.
- **Marking the slot before checking it.** Then every digit finds its own mark. The string `7` would return 7, and the answer is -1.
- **Treating 0 as "nothing found".** In `00` the answer is the digit 0. Code such as `return found or -1` gives -1.

### Cost

Each digit read costs one check and at most one mark, so the time is O(n). There are never more than ten slots, so the space is O(1).

In fact the scan never gets far, however long the string is. The picture below reads ten digits that are all different.

<figure data-figure="ten-slots"></figure>

Ten different digits mark all ten slots, so an eleventh digit must be a repeat. This is the pigeonhole principle: more items than slots means two items share one. So even with 100,000 digits, we read at most eleven.

The same limit helps the first approach, which makes at most 55 comparisons. Both are fast here. The slots win when there are many more possible characters than ten.
