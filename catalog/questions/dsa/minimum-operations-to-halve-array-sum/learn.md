## Pattern

Greedy with a max-heap: take the biggest item, change it, put it back, and repeat until a goal is met.

## Key insight

The biggest number has the biggest half, so each operation halves it. Halves only get smaller, so the first few taken this way are the biggest there are, and no other plan removes more in as many operations. What is left of a number goes back, because it can be the biggest again. A max-heap keeps the biggest in front without reading the rest.

## Questions that lead there

1. Show `question`. What is the sum, and how much of it has to go?
2. How much does one operation remove from each of the three numbers?
3. Which number would you halve first, and why?
4. After that, is the same number still the best one? How would you find out?
5. Show `biggest-each-time`, then step through it. Before each step, ask which number comes next.
6. Look at the halves removed, in the last column. Why can they never grow?
7. So could any three operations reach the goal in this example?
8. What if we sorted the numbers once and halved each a single time? Ask for a guess, then step through `once-each`.
9. How many operations can we ever need for `n` numbers? What does halving every number once remove?
10. How many reads is the scan for 100,000 equal numbers? How many numbers changed between two scans?
11. What do we need to have in front of us before each operation? Show `biggest-in-front` at its start.
12. Step through `biggest-in-front`. Before each step, ask whether the half that goes back will land in front.

## Traps

- **Halving each number only once.** Ask: "Is what is left of the big one still bigger than the rest?" Let them run `sorted-once-trap`.
- **Rounding the halves down.** Ask what half of 1 is, and whether the total removed can ever reach the goal. Let them run `single-value`.
- **Working out the goal again from the current sum.** Ask which sum the drop is measured against. Let them run `example-4`.
- **Using a min-heap by mistake.** Ask which number the heap hands over first. Let them run `one-dominant`.
- **Going on when the drop is exactly half.** Ask whether that is enough. Let them run `example-3`.

## Prerequisites

- What a heap does: it hands over its biggest item, and takes in a new one, in O(log n) time.
- Floating-point numbers, which can hold a half.
- Saying why a greedy choice is safe, at least informally.
