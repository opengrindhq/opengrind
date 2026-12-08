## Try every triple

Three nested loops visit every triple of positions i < j < k, and count each one whose sum is below the target. This is correct. But a list of 3,500 values has about 7 billion triples, so it is far too slow at the top of the limit. It is fine for a short list.

## Sort, fix the first value, then count with two pointers

Sort the values first. Sorting does not change the answer, because the count depends only on the values, not their order.

For each first position i, set a left pointer just after i and a right pointer at the end. Look at the sum of the three values.

- If the sum is below the target, the value at the right pointer can be replaced by any value down to the left pointer, and the sum only gets smaller. So all of those positions work with the left pointer. Add the gap between the pointers at once, then move the left pointer forward.
- If the sum is not below the target, the right value is too large, so move the right pointer inward.

Each first position takes O(n) steps, so the total is O(n^2) time. The extra space is O(1), apart from the sort.

## Walk through example 1

Sorted, the values are -1, 0, 2, 4, 5 and the target is 4. With the first value -1, the left pointer starts on 0 and the right pointer on 5. The sum is -1 + 0 + 5 = 4, not below 4, so the right pointer moves to 4. The sum is -1 + 0 + 4 = 3, which is below 4. Every right value from the position after the left pointer up to the right pointer works with 0 and -1: that is 2 and 4, so the count rises by 2. The left pointer moves to 2, and -1 + 2 + 4 = 5 is not below 4, so the right pointer moves in and the pointers meet. The total is 2.
