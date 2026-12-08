## Test every value up to the bound

Go through each value from 1 to bound. A value is powerful when it equals some power of x plus some power of y. Subtract each power of x that is below the value, and check whether the remainder is a power of y. Keep the values that pass.

This is correct. A base of 1 has only one power, so the loop over powers stops early for it. The cost is the scan: about bound values, each checked against roughly log bound powers. Time is O(bound · log bound), and space is O(log bound). When bound is a million and x is 2, that is about twenty million checks, most of them repeating work the powers already settled.

## Combine the short lists of powers

Only a few powers of each base fit under the bound. List the powers of x up to bound, and the powers of y up to bound. Every powerful number is the sum of one power from each list, so add every combination and keep the sums that are at most bound. A set removes repeats, since two combinations can give the same sum.

Take the first example, x = 4, y = 3, bound = 20. The powers of 4 are 1, 4 and 16. The powers of 3 are 1, 3 and 9. The sums at most 20 are 1 + 1 = 2, 1 + 3 = 4, 1 + 9 = 10, 4 + 1 = 5, 4 + 3 = 7, 4 + 9 = 13, 16 + 1 = 17 and 16 + 3 = 19. The sum 16 + 9 = 25 is too large, so it is dropped.

Each base has at most about log bound powers, so there are about log² bound combinations. Time is O(log² bound) and space is O(log² bound).
