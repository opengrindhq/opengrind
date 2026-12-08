## Try every subset

With at most twelve elements there are at most 4,096 subsets. Number them with a bit mask: bit `i` of the mask says whether element `i` is in the subset. For each mask, XOR the chosen elements to get the subset's total, and add it to a running sum.

This is correct and needs no insight. Time: O(2ⁿ × n). Space: O(1).

## Count each bit across the subsets

Look at one bit position. The XOR total has that bit set exactly when an odd number of the chosen elements have it set. Take any element that has the bit. Each subset that includes it can be paired with the same subset without it. One of each pair has an odd count and one has an even count, so exactly half of all the subsets set the bit.

So the total contributes that bit's value times 2ⁿ⁻¹ for each bit that some element has. Those bits are exactly the bits of the OR of all elements, so the answer is that OR times 2ⁿ⁻¹.

Walk through `nums = [2, 4]`. The OR is 6, and n − 1 = 1, so the answer is 6 × 2 = 12. The four subsets total 0, 2, 4 and 6, which sum to 12.

Time: O(n). Space: O(1).
