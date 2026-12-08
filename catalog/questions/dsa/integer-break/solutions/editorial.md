## Try every first piece

Any split starts with some first piece. Cut off a first piece of each size from 1 to `n - 1`, and find the best product for the rest. The rest may stay whole as one piece, or be split further, so take the better of the two at each step. This is correct, but every level of the recursion tries every size again, so the work doubles with each extra unit of `n`: O(2^n) time.

## Fill in the best product for every size

Store the best product for each size from 2 up to `n`. The best for size `m` is the best over every first piece `first`, comparing `first` times the rest kept whole against `first` times the best split of the rest. Each size looks at smaller sizes that are already filled in: O(n^2) time, O(n) space. At `n` = 58 this is instant, so it is a fine answer in an interview.

## Use as many threes as possible

Pieces of size 1 never help. Among the rest, a piece of 3 gives the most product for its size, so use as many of them as you can. Take 3 off `n` while more than 4 is left. The leftover is 2, 3 or 4, and a 4 kept whole is as good as two 2s. Multiply the threes by the leftover. Two special cases stay: 2 must be split into 1 and 1, and 3 into 1 and 2.

Walk through `n = 8`. Take off a 3, leaving 5, which is more than 4, so take off another 3, leaving 2. The threes give 3 × 3 = 9, and the leftover 2 gives 9 × 2 = 18. That matches splitting 8 into 3, 3 and 2.

Each step takes a 3 off, so there are about n / 3 steps: O(n) time, O(1) space.
