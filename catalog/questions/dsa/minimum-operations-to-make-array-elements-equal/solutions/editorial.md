## Try every target

Pick any value as the target. One operation can turn any element into any value, so every element that differs from the target needs exactly one operation. The cost of a target is therefore the number of mismatches. Try each distinct value as the target and keep the smallest cost. This is correct, but counting mismatches is a full pass for every target. With `d` distinct values it takes `O(n * d)` time, which is `O(n^2)` in the worst case, and `O(d)` extra space for the set of distinct values.

## Count and keep the most common

The cost of a target is `n` minus the number of elements equal to it. So the cheapest target is the value that appears most often. Count every value with a hash map in one pass, take the highest count, and return `n` minus it. This is `O(n)` time and `O(n)` space for the counts.

Walkthrough on `[7, 3, 7, 7, 3, 8]`: `n` is 6. The counts are 7 three times, 3 twice and 8 once. The highest count is 3, so the answer is 6 - 3 = 3. With 7 as the target, the two 3s and the 8 each need one operation, which is three operations in total.
