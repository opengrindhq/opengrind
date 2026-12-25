## Pattern

Greedy with a max-heap: take the largest item, change it, put it back, and repeat.

## Key insight

A larger pile never gives fewer stones, so each operation halves the largest pile. That is also the best plan overall. Piles only shrink, so every piece left behind is no larger than any piece already taken. A max-heap keeps the largest pile in front without reading the rest.

## Questions that lead there

1. Show `question`. How many stones does each of the three piles lose if we halve it now?
2. Which pile would you halve first, and why?
3. After that, is the same pile still the best one? How would you find out?
4. Show `largest-each-time`, then step through it. Before each step, ask which pile comes next.
5. Look at the stones removed, in the last column. Why can those numbers never grow?
6. So could a different plan remove more stones? What would its pieces have to be?
7. What if we shared the operations out and took the piles in turn? Ask for a guess, then step through `in-turn`.
8. How many piles does the scan read in all, for 100,000 piles and 100,000 operations? How many piles changed between two scans?
9. What do we need to have in front of us before each operation? Show `largest-in-front` at its start.
10. Step through `largest-in-front`. Before each step, ask whether the kept size will land in front.
11. What happens once every pile holds one stone?

## Traps

- **Working through the piles in turn.** Ask: "What is the large pile doing while the small ones take their turns?" Let them run `round-robin-trap`.
- **Halving each of the largest piles only once.** Ask: "Can one pile be the best choice twice?" Let them run `example-4`.
- **Rounding the wrong way.** Ask how many stones a pile of 7 loses, and how many it keeps. Let them run `odd-pile-trap`.
- **Using a min-heap by mistake.** Ask which pile the heap hands over first. Let them run `round-robin-trap`.

## Prerequisites

- What a heap does: it hands over its largest item, and takes in a new one, in O(log n) time.
- Whole-number division, which rounds down.
- Saying why a greedy choice is safe, at least informally.
