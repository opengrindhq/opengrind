## Pattern

Greedy: take the smallest number that is still allowed, then see that the numbers taken follow a formula.

## Key insight

Each number clashes with only one other number, `k - x`. Keep the smaller of the two. That leaves the numbers from 1 to half of `k`, then `k` and everything above it.

## Questions that lead there

1. Show `question`. If there were no rule about `k`, which numbers would you choose?
2. Now take `n = 5`, `k = 6`. Which numbers can't be in the same set as 1?
3. How many other numbers can one number ever clash with?
4. A set can hold only one of two partners. Which one do you want, and why?
5. Show `walk`, then step through it. Stop at 3: what is its partner, and may we take it? If they skip it, show `half-skipped` to see what that costs.
6. Stop at 6. What would its partner have to be? What about any number above 6?
7. Look at the last step of `walk`. What shape do the green numbers make?
8. Given only `n` and `k`, how many numbers come from the first run? Where does the second run start?
9. How do you add up a run of consecutive numbers without a loop? Show `two-runs`, then step through it.
10. What happens to the second run when `n` is smaller than half of `k`?

## Traps

- **Skipping half of k.** Ask: "How many 3s does the set hold?" Let them run `trap-even-half-long`.
- **Skipping k itself.** Ask which positive number could be added to k to give k. Let them run `trap-small-k`.
- **Taking all numbers up to half of k when fewer are needed.** Let them run `example-3`, where n is 1 and half of k is 25.
- **Stopping after visiting n numbers.** Skipped numbers don't count. Let them run `example-4`.

## Prerequisites

- Checking whether a set holds a value.
- Adding up consecutive numbers: (first + last) × how many ÷ 2.
