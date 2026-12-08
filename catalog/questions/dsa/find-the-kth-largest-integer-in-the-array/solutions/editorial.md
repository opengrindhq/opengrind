## Count how many are at least each candidate

The k-th largest value is the largest value that at least k entries are greater than or equal to. So for each candidate, count the entries that are at least as large, using the length-then-text order. Keep the largest candidate that reaches k. Each comparison costs up to the length of a string, so this is O(n^2 * L) time with L at most 100, and O(1) extra space. With 10,000 entries it makes about 10^8 comparisons, so it is too slow at the limits.

## Sort by length, then text

Order the strings so that longer ones come first. Strings of equal length come next, largest text first. Once sorted, the k-th largest is the entry at position k minus one. Sorting costs O(n log n) comparisons, each costing up to the length of a string, so O(n log n * L) time and O(n) extra space for the sorted copy.

Comparing by length first is what makes this work without converting to integers. A string with no leading zero and more digits is always the larger number, so the comparison never needs the value of the digits.

Walkthrough on the second example, `nums = ["5", "5", "4", "30"]` and `k = 3`. Longer strings come first, so 30 leads. Then the single-digit strings in text order give 5, 5, 4. The third entry is the second copy of 5, so the answer is "5".
