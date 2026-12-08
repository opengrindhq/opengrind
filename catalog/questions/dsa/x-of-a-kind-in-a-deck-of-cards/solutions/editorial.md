## Try every group size

Count how many cards show each number. Now try each possible group size `x` from 2 up to the length of the deck. A size works when every count divides evenly by it. If one size works, return true. If none does, return false.

This is correct. Each size needs one pass over the counts, so the work is O(n × k) time, where k is the number of distinct numbers, and O(k) space.

## Greatest common divisor of the counts

Any valid group size must divide every count. So the biggest valid size is the greatest common divisor of all the counts. If any size works, this one does too, because every valid size divides it.

So fold the counts into one number, their greatest common divisor, and check it is at least 2. Folding two numbers takes a few steps with the Euclidean method, and each count is folded once.

On the first example, the counts are 4 for the number 5 and 2 for the number 8. Their greatest common divisor is 2, which is at least 2, so the answer is true. Groups of two work.

Counting takes one pass over the deck, and each fold takes a few steps: O(n) time, O(k) space.
