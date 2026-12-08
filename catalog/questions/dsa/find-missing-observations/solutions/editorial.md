## Try every set of lost rolls

Each lost roll can be any face from 1 to 6. Fill the `n` lost rolls one at a time, trying each face, and stop at the first full set whose total is right. Any valid set is accepted, so the first match is a correct answer. If no set matches, the answer is empty.

This is correct, but the number of sets is `6^n`. Once `n` is more than a few, the search cannot finish.

## Find the total, then split it evenly

The lost rolls only matter through their total. For the whole set to average to `mean`, the lost rolls must total

`needed = mean × (m + n) − (sum of the known rolls)`

Those `n` rolls can total anything from `n` (all ones) to `6n` (all sixes). If `needed` falls outside that range, return an empty array.

Otherwise split `needed` into `n` parts that differ by at most one. Divide `needed` by `n`: the quotient is the base value, and the remainder says how many rolls get one extra. Those rolls get the base plus one, and the rest get the base. Both values stay in range, because the total is at most `6n`.

Walk through example 1, `rolls = [6, 1, 4]`, `mean = 3`, `n = 3`. The known rolls total 11, and `3 × (3 + 3) = 18`, so `needed = 7`. That is between 3 and 18. Dividing 7 by 3 gives 2 with a remainder of 1, so one roll is 3 and two are 2. The answer is `[3, 2, 2]`. Check the average: `(6 + 1 + 4 + 3 + 2 + 2) / 6 = 3`.

Cost: O(m + n) time for the sum and the output. O(n) space for the answer.
