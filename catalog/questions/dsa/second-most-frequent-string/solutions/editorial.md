## Count, then rank

Count how many times each word appears. A hash map does this in one pass: each word is looked up once and its count goes up by one. Then list the distinct words and sort them by count, highest first. The second word in that list is the answer. Every count is different, so that place is never a tie.

Counting takes O(n) time, where n is the number of words. Sorting the k distinct words takes O(k log k). Every count is different, so k is at most about the square root of 2n, and the sort is small next to the counting pass. The total is O(n). The map needs O(k) space, which is at most O(n).

If only one distinct word exists, there is no second place, so the answer is an empty string.

## Walk through example 1

The words are pear, fig, pear, pear, kiwi, fig.

The counts are pear 3, fig 2 and kiwi 1.

Ranked from highest count to lowest, the order is pear, fig, kiwi. The second word is fig.

## Why not index into the list

The second item in the original list says nothing about frequency. The first appearance order can put a rare word in second place. Only the counts decide the ranking, so the words must be ranked by count before picking one.
