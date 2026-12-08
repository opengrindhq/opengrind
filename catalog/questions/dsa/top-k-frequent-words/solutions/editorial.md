## Count, then pick the best

Counting is one pass over the list. Each word then has a count, and the answer is the words in a single order: higher count first, and alphabetical order for ties. Take the first k of that order.

## Sort the distinct words once

Sort the distinct words with one key, the count from high to low and then the word. Take the first k. Counting costs O(n). Sorting the d distinct words costs O(d log d). With at most 500 words this is quick, and that is the approach to write first.

## Pick the best word k times

A simpler idea is to pick the best remaining word, k times, scanning every distinct word each time. It gives the same answer, in O(k × d) time. It is correct and still fine at these sizes, but it repeats the same scan again and again.

## A walk through example 1

In `["pear", "fig", "pear", "apple", "fig", "pear"]`, the counts are pear 3, fig 2 and apple 1. Sorted by count, the order is pear, fig, apple. With k equal to 2, the answer is pear and fig.

## Why the limits are small

The list has at most 500 words of at most 10 letters. Sorting a few hundred words takes no time at all, so the simple sort is the right answer here. The follow-up asks what changes when k is small and the list is much longer. Then a heap of size k keeps the work near O(n log k).
