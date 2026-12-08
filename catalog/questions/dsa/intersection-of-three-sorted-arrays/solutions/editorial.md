## Compare every triple

Take each value from the first list, and check it against every value in the second and third lists. If all three match, the value is shared.

This is simple and always correct. But it looks at every combination of one value from each list, which is the product of the three lengths: O(n1 * n2 * n3) time, O(1) extra space. With lists of 1000 values each, that is about a billion combinations.

## Move the three pointers forward

Keep one position in each list, starting at the front. Compare the three front values.

If they are all equal, that value is shared. Record it and move all three positions forward.

If they are not all equal, the smallest front value can't be in all three lists. Every list holding that smallest value moves forward by one. Nothing else moves, because the other lists may still reach the next match.

Stop as soon as any list runs out, since no later value can be shared.

On the first example, `arr1 = [1, 3, 4, 5, 7]`, `arr2 = [2, 3, 5, 7, 9]`, `arr3 = [1, 3, 5, 6, 7, 8]`. The fronts are 1, 2, 1, so the smallest is 1: move the first and third lists. The fronts are 3, 2, 3, so move the second list. The fronts are 3, 3, 3, a match: record 3 and move all three. The fronts are 4, 5, 5, so move the first list. The fronts are 5, 5, 5: record 5. The fronts are 7, 7, 6: move the third list. The fronts are 7, 7, 7: record 7. The first list has no values left, so the walk stops with `[3, 5, 7]`.

Each step moves at least one position, so the work is O(n1 + n2 + n3) time, with O(1) extra space beyond the answer.
