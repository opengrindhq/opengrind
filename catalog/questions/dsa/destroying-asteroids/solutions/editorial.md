## Each round, take the largest one that fits

Every asteroid the planet can beat now is still beatable later, because the planet only grows. So it does not matter which of those it takes first. Keep taking any asteroid it can beat, until none fits or none is left. Taking the largest one that fits is one valid way to do this. Scanning the whole list each round is what makes it slow: with 100,000 asteroids, that is about 5 billion checks. Time O(n²). Space O(n) for the copy.

## Sort the asteroids and go in order

Going smallest first is always at least as good. The smallest remaining asteroid is the easiest to beat, and destroying it adds mass that helps with every other asteroid. So sort the list from smallest to largest, and go through it in that order. If the planet is smaller than the next asteroid, no order can work, so return `false`. Otherwise add its mass to the planet and continue. If every asteroid is destroyed, return `true`.

On the first example, `mass = 6` and `asteroids = [2, 10, 4]`, the sorted order is 2, 4, 10:

| Asteroid | Planet before | Beaten? | Planet after |
|---|---|---|---|
| 2 | 6 | yes | 8 |
| 4 | 8 | yes | 12 |
| 10 | 12 | yes | 22 |

All three are destroyed, so the answer is `true`.

Time O(n log n), for the sort. Space O(1) extra if the list is sorted in place, or O(n) for a sorted copy. The planet's mass can reach about 10^10, which does not fit in a 32-bit integer, so the running total needs a 64-bit type in languages that have one.
