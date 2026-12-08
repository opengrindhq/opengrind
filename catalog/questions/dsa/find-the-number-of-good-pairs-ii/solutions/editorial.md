## Check every pair

Go through every position of nums1 and every position of nums2. For each pair, multiply the nums2 value by k and check whether the nums1 value divides by that product. Count the pairs that pass.

This is clearly correct. It is also slow: with 100,000 values in each list there are 10,000,000,000 pairs, so the time is O(n · m).

## Tally the first list, then sum over multiples

Many pairs share the same target. The target for a nums2 value y is t = y · k, and the answer for that target is the same no matter how many times it comes up. So work out each target's answer once.

First, tally nums1: count[v] is how many positions hold the value v. For a target t, the nums1 values that t divides are exactly t, 2t, 3t and so on, so the answer for t is count[t] + count[2t] + count[3t] + ... up to the largest value. Targets above the largest nums1 value give 0 and are skipped.

Take the second example, nums1 = [9, 18, 4], nums2 = [3, 2], k = 3. The tallies are 1 at 4, 9 and 18. The first nums2 value gives the target 9, and the tallies at 9 and 18 add up to 2. The second gives the target 6, and the tally at 18 is 1 (6 and 12 have none). The total is 3.

The sums over distinct targets cost about V divided by t each, where V is the largest nums1 value. Those costs add up to roughly V log V. Each nums2 value then costs one lookup.

Time is O(n + m + V log V). Space is O(V). The total can reach 10^10, so use a 64-bit integer.
