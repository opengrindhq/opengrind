Koko has some heaps of bananas. Entry `i` of `piles` says how many bananas heap `i` holds.

She picks one eating speed `s`, a whole number of bananas per hour, and keeps it. Each hour she picks one heap and eats `s` bananas from it. If the heap has fewer than `s` left, she finishes it and eats nothing more that hour.

<figure data-figure="question"></figure>

Return the smallest `s` that lets her finish every heap within `h` hours.

## Constraints

- `1 <= piles.length <= 10^4`
- `piles.length <= h <= 10^9`
- `1 <= piles[i] <= 10^9`
