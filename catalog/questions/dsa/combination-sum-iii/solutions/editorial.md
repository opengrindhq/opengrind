## Check every set of k digits

There are only nine digits, so every set of k of them can be listed. `combinations(1..9, k)` gives all of them. Keep the sets whose digits add up to n. There are at most 126 sets of any size, so this is quick: O(C(9, k) * k) time.

It is correct, and it is fine to write in an interview. It just does more work than it needs to, because it builds sets that were never going to add up.

## Pick digits in increasing order

Build each set one digit at a time, and only allow a digit bigger than the one before it. That makes every set appear exactly once, in order, with no reshuffled copies.

Keep the sum still needed. Before trying a digit, check it is not bigger than what remains. Since the digits increase, once one digit is too big, every later digit is too big too, so the loop can stop. When a set has k digits, record it if nothing remains.

Walk through `k = 3, n = 6`. Start with 1, leaving 5. Then 2, leaving 3. Then 3, leaving 0 with three digits: record [1, 2, 3]. Going back, 4 is bigger than the 3 left, so that branch stops. Starting with 1 and then 3 leaves 2, and the next digit would have to be bigger than 3 yet no bigger than 2, so that branch ends too. The only set is [1, 2, 3].

Both methods do a constant amount of work, since nine digits give at most 2^9 partial sets. The cuts just stop most of them from being built.
