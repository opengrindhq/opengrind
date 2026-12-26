## Pattern

Go straight to the cells that count, check each value for being prime, and keep the best one. The check is trial division: try small divisors in turn, and stop once `d × d` is more than the value.

## Key insight

Divisors come in pairs that multiply to the value. The smaller one of a pair is never above the square root. So if no number from 2 up to the root divides the value, it is prime. Near 4 million, that is about 2,000 tries, not 4 million.

## Questions that lead there

1. Show `question`. In row `i`, which column is on the main diagonal, and which is on the other diagonal?
2. How many cells is that in a grid of 300 rows? Do we need to read the rest?
3. Once we have a prime, which values can we skip without checking? Show `walk`, then step through it.
4. Why does it do no harm to read the middle cell twice?
5. How would you check that 11 is prime with no cleverness at all? Show `try-all`, then step through it.
6. How many tries would a prime near 4 million take that way?
7. If 2 divides 10, what other divisor do you know now, without trying it? If both numbers of a pair were large, what would their product be? So how large can the smaller one be?
8. So when can the search stop? Show `stop-early`, then step through it. At the end, ask why no orange number can divide 11.
9. Where does the search stop for 9? Show `searches`, then step through it.
10. What does the search do with 1? Show `one-called-prime`, then step through it.

## Traps

- **Only the main diagonal.** Ask: "Which cells lie on the other diagonal?" Let them run `anti-wins`.
- **Calling 1 prime.** Ask: "How many divisors does the search try for 1?" Let them run `one-is-not-prime`.
- **Stopping one short.** Ask: "Which number shows that 25 is not prime?" A search that stops just before the root calls it prime. Let them run `prime-squares`.

## Prerequisites

- Reading a grid by row and column numbers that start at 0.
- Loops with an early return, and the remainder operator.
- What a square root is.
