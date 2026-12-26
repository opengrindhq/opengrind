## Try every factor in any order

Finding two factors of `n` is easy. The hard part is that each factor may split again, and the same combination can turn up in many orders.

Start with the simplest search. Pick any factor of `n` and divide it out. What was taken and what is left already make one combination. Then split what is left in the same way.

The picture below does this for 18. Each box is what is left, and each line is the factor divided out. To spot repeats, each combination is sorted and kept in a set. Watch the orange boxes: they find something the set already holds.

<figure data-figure="every-order"></figure>

It is correct, because every order of every combination is tried. But 18 has three combinations, and the search built seven. For 2²³, near the limit, it builds over four million lists to find 1,254 combinations.

Each call is slow too. It tries every number below what is left, so the first call alone takes O(n) steps. The recursion is at most log₂ n deep, because each factor at least halves what is left. That is O(log n) space, besides the answer.

## Search factors in non-decreasing order

Build each combination in one order only: smallest factor first. Then no repeat is ever made, and no set is needed.

So each call remembers the last factor taken and never tries a smaller one. What is left becomes the last factor of the combination, so it must not be smaller either.

That second rule tells us where to stop. Say we divide `left` by `f`. If `f × f` is more than `left`, the partner `left / f` is smaller than `f`: out of order. So we try factors only up to the square root of `left`.

The picture below runs it on 18, in the same tree. The row on top shows which factors are worth trying in each call. Watch the crossed boxes: the four that only made repeats are never built.

<figure data-figure="in-order"></figure>

This is backtracking: take a factor, go deeper, then take it back and try the next one. The list of factors taken is shared by every call, so each call must remove its own.

### Why nothing is missed or repeated

Write any combination with its factors sorted. Take them from the left, one at a time. Each but the last is no smaller than the one before, and no bigger than the square root of what is left. The last is what remains. So the search reaches that list. It builds sorted lists only, so it reaches each combination once.

Two near-misses break this. Stopping just before the square root loses `7 × 7` for 49. Making the next factor strictly bigger loses `3 × 3 × 9` for 81.

### Cost

Each combination found starts one call, and a call on `left` tries at most `√left` factors. With `k` combinations that is O((k + 1) · √n) time. For a prime near 10 million, that is about 3,160 tries instead of 10 million.

The recursion and the shared list are at most log₂ n long, so the extra space is O(log n), besides the answer.
