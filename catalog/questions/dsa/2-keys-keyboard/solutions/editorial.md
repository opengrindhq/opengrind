## Try every divisor

Work out the fewest steps for each length from 1 up to n. A length `i` can be reached from a shorter length `d` that divides it. From `d` letters, one copy and `i / d - 1` pastes give `i` letters, so the cost is the best cost for `d` plus `i / d`. Take the cheapest divisor for each `i`. This is correct, and it takes O(n²) time and O(n) space. For n = 1000 that is about half a million steps, which is fast enough here.

## Add up the prime factors

A screen of `d` letters that you multiply by `a` costs `a` steps. Splitting `a` into smaller multiplying steps never costs more. If `a = p × q` with both at least 2, then `p + q ≤ p × q`. So every multiplying step should be a prime. The answer is the sum of the prime factors of n, counted with repeats.

Trial division finds them. Divide out each `d` while it fits, and stop once `d × d` passes what is left. Whatever remains above 1 is a prime, and it is added last. This takes O(√n) time and O(1) space.

Take n = 12. Its prime factors are 2, 2 and 3, so the answer is 2 + 2 + 3 = 7. The steps are: one copy and one paste to reach 2 letters, one copy and one paste to reach 4, then one copy and two pastes to reach 12. That is 2 + 2 + 3 steps.
