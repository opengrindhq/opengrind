## Pattern

One pass over the rows, keeping a running best.

## Key insight

A customer's wealth is one row's total, so the answer is the largest row total. Each row can be finished before the next one starts, so a single number holding the best so far is enough.

## Questions that lead there

1. What is one customer's wealth? How many numbers do you add for it?
2. Which numbers belong to the same customer, a row or a column?
3. How many customers' wealth must you find before you can answer?
4. Which of those totals do you need to keep as you go?
5. What should the best start as, and why is that safe here?

## Traps

- **Taking the largest single balance.** Ask: "Does the biggest single account always belong to the richest customer?" Let them run `split-accounts`.
- **Adding down the columns.** Ask: "Whose balances does one column add up?" Let them run `one-rich-bank-row`.

## Prerequisites

- Reading a grid of numbers row by row.
- Keeping a running maximum.
