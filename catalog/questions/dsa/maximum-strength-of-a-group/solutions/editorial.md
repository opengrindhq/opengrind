## Try every group

A group is a choice of some of the values. There are at most 2^13 - 1 = 8191 non-empty groups, so the simplest correct method is to multiply the values in each group and keep the largest product. Each group takes at most 13 multiplications, so the time is O(2^n * n) and the space is O(1). With this many values it is fast, so no test here is too slow for it.

## Keep the positives, pair up the negatives

A product is bigger when it has more positive values in it, so the group should take every positive value. Negative values flip the sign, and two of them make the sign positive again. So the group should take the negatives in pairs.

If there is an odd number of negatives, one of them must stay out. Leave out the one closest to zero, since that costs the least size. If nothing is left at all, the answer is a zero if the list has one, or otherwise the largest single value, which is the only choice.

Sorting the negatives takes O(n log n) time, and the space is O(n).

Take `nums = [2, -3, 5, -4, -1]`. The positives are 2 and 5. The negatives sorted are -4, -3, -1, which is an odd count of three, so -1 is left out. The group 2, 5, -4, -3 has strength 2 × 5 × (-4) × (-3) = 120. The brute force gives the same answer.
