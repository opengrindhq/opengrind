## Pattern

Greedy with a max-heap: take the largest item, change it, put it back, and repeat.

## Key insight

A larger element never saves less when it is halved, so each operation goes to the largest element. That is also the best plan overall. An element only gets smaller, so its savings never rise, and always taking the largest one collects the k largest savings of all. A max-heap keeps the largest element in front without reading the rest.

## Questions that lead there

1. Show `question`. How much does the sum drop if we halve the 10? The 5? The 3?
2. Which element would you halve first, and why?
3. After that, is the same element still the best one? How would you find out?
4. Show `rescan`, then step through it. Before each step, ask which element comes next.
5. Look at the last column. Why can those numbers never grow?
6. Halve the 28 until it is 0. What does each halving save, and what do the savings add up to? Show the first stage of `savings`.
7. We may take five numbers from that grid. Which five would you want? Show the next stage.
8. Can we really get those five, in that order? Show the last stage.
9. What if we sorted once and halved each element one time? Ask for a guess, then step through `halve-once`.
10. How many elements does the scan read in all, for 100,000 elements and 100,000 operations? How many changed between two scans?
11. What do we need in front of us before each operation? Show `heap-walk`, then step through it. Before each step, ask whether the half will land in front.
12. What happens when k is larger than we can use? Step through `nothing-left`.

## Traps

- **Halving each element only once.** Ask: "After you halve the 16, which element is the largest?" Let them run `halve-once-trap`.
- **Using a min-heap by mistake.** Ask which element the heap hands over first. Let them run `one-big-cut`.
- **Rounding the half up.** Ask what half of 3 becomes, and half of 1. Let them run `single-halved-thrice`.
- **Adding up in 32 bits.** In C++ or Java, ask how large the sum can get for 100,000 elements. Let them run `all-max`.

## Prerequisites

- What a heap does: it hands over its largest item, and takes in a new one, in O(log n) time.
- Whole-number division, which rounds down.
- Saying why a greedy choice is safe, at least informally.
