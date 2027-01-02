## Pattern

Dynamic programming over subsequences, where the state is the length's parity, the product and the alternating sum, and all the sums of one parity and product sit in a bitset.

## Key insight

Two subsequences with the same parity, sum and product have the same future, so remember the state once. A new number moves every sum of a row by the same amount. A product over the limit stays in play, since a 0 later makes it 0.

## Questions that lead there

1. Show `question`. If you take the 5 and then the 2, what is the alternating sum? What is the product?
2. What decides whether the next number you take is added or subtracted?
3. How would you find the answer with no cleverness at all? Show `every-pick`, then step through it.
4. Two boxes in that tree say the same. What could a later number do to one and not to the other?
5. So what must you remember about a subsequence, and what can you forget?
6. How many different products can there be up to 5000, when no number is over 12?
7. Take every sum that goes with one parity and one product. What does reading a 2 do to all of them?
8. Show `sliding-rows`, then step through it. Before each step, ask which row the arrow will land in.
9. The product is over the limit. Is that subsequence finished? Show the last steps again.
10. How could a computer move a whole row of sums at once?

## Traps

- **Dropping a product over the limit.** Ask what one more number could do to it. Let them run `over-then-zero`.
- **Taking the sign from the place in the list.** The sign comes from the place in the subsequence. Skipping the 0 in `example-3` makes the 5 the first number taken.
- **Counting the empty subsequence.** It has sum 0, so it gives a false answer when k is 0. Let them run `single-no-answer`.
- **Using a number twice.** If new rows go straight into the rows being read, the same number may be taken again. Ask why they are collected apart. Try the single number 3 with k equal to 0 and a limit of 9: this bug answers 9, not -1.

## Prerequisites

- Recursion that takes or skips each number.
- Remembering answers to smaller problems, as in a subset sum.
- Shifting bits left and right.
