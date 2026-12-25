## Pattern

Binary search on the answer: try a size, count the shares it gives, and rule out every size on one side of it.

## Key insight

A bigger share never fits into a pile more times. So the sizes split once, into enough shares and too few, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. There are 21 candies and 5 children. Can each child get 4?
2. How do you count the shares of one size over all the piles? Show `one-size`, one stage at a time.
3. With no cleverness at all, how would you find the largest size that feeds everyone? Show `try-each`, then step through it.
4. How much work is that for 100,000 piles, each up to 10 million candies?
5. Make the share one candy bigger. Can any pile give more shares than before?
6. So what do the counts look like across all the sizes? Show `one-block`, one stage at a time.
7. You try one size and it gives enough. Which sizes are settled? What if it gives too few?
8. What is the largest size worth trying? Where should the low end start, if maybe no size works?
9. Which size should you try first? Show `halve-sizes`, then step through it.
10. When mid gives enough, why does lo move onto mid and not past it?
11. What if there are fewer candies than children? Show `none-works`, then step through it.

## Traps

- **Dividing the total by k.** Ask what happens to the candies left over in each pile. Let them run `wasted-rest-trap`.
- **Counting piles, not shares.** Ask whether one pile can feed more than one child. Let them run `must-split-trap`.
- **Looking at one pile at a time.** Ask what the other piles can add. Let them run `three-piles-six`.
- **Starting the low end at 1.** Ask what the search returns when nothing works. Let them run `one-pile-too-many`.
- **Rounding the middle down.** Ask what the middle is when the ends are next to each other, and whether the range then shrinks. Let them run `one-pile-split`.
- **Counting shares in a 32-bit integer.** Ask how many shares of 3 candies 100,000 big piles give. Let them run `overflow-total`.

## Prerequisites

- Binary search over a sorted range.
- Integer division, which rounds down.
- Why a sum can need 64 bits.
