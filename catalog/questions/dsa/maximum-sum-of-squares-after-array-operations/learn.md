## Pattern

Treat each binary column on its own, then share out its ones greedily, the largest value first.

## Key insight

A move never changes how many ones a column holds. It only lets them rise into the larger number, and that always raises the sum of squares. So the best `i`-th value holds every bit that at least `i` numbers had, and the counts alone give the answer.

## Questions that lead there

1. Show `question`. One move turned 1 and 2 into 0 and 3. Can you reach a sum larger than 25?
2. Write two numbers in binary, one above the other. In one column, what do AND and OR do to two ones, to a single one, and to none? Show `one-move`, up to the row after the move.
3. How many ones does a column hold before a move, and how many after?
4. The larger number gained 4 and the smaller one lost 4. What happened to the sum of squares? Now show the sums.
5. So would you rather have your `k` values close together or far apart?
6. How would you make the first value as large as any moves can? What would you do next? Show `push-up`, then step through it.
7. Look at the last step. How high is each column's pile, and could you have known that before any move?
8. If exactly three numbers have some bit, which of your values can hold it?
9. So how do you get the second value from the first one? Show `read-rows`, then step through it.
10. A value can be close to 2^30. What goes wrong when you square it in 32 bits?

## Traps

- **Asking for one number too many.** The second value needs a bit in at least two numbers, not in more than two. Ask: "Two numbers have this bit. Can the second value have it?" Let them run `trap-one-off-counts`.
- **Counting only the numbers you plan to pick.** The other numbers have ones to give as well. Ask where the ones of an unpicked number can go. Let them run `decreasing-powers`.
- **Squaring in too small a type.** Ask how many binary digits a square of a 30-digit number can have. Let them run `one-big-among-ones`.
- **Taking the remainder too early.** The values are chosen by their true size. Only the sum is reduced, so ask at which line the remainder is safe.

## Prerequisites

- Binary digits, and reading one of them with a shift and `& 1`.
- What bitwise AND and OR of two numbers give.
- Adding under a modulus.
