## Sort everything, then take the middle

Join the two lists, sort the result, and read the middle. For an odd count that is the middle number. For an even count it is the average of the two middle numbers. This gives the right answer, and at 2,000 numbers it is quick. But it reads every number, and the statement asks for a time that grows only with the logarithm of the total. Time is O((m+n) log(m+n)) and space is O(m+n).

## Search for the cut in the shorter list

Think of the merged list cut into a left half and a right half, with the median on the edge of that cut. Take i numbers from the first list and j = half - i from the second, where half is how many numbers the left half holds. The cut is right when the largest number on the left is at most the smallest number on the right, in both lists.

Search i with binary search over the shorter list. If the first list's left edge is bigger than the second list's right edge, the cut in the first list is too far right, so move it left. Otherwise move it right. Once the cut is right, an odd total gives the largest number on the left, and an even total gives the average of the largest on the left and the smallest on the right. Time is O(log(min(m, n))) and space is O(1).

Walk through `[2, 6]` and `[3, 5, 8, 10]`. The total is 6, so the left half holds 3. The shorter list is `[2, 6]`. Try i = 1, which takes 2 from it and therefore j = 2, taking 3 and 5. The left edges are 2 and 5, and the right edges are 6 and 8. Each left edge is at most the other list's right edge, so the cut is right. The total is even, so the answer is (5 + 6) / 2 = 5.5.
