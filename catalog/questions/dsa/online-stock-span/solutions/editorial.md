## Look back through every earlier day

Keep every price. For a new price, count backwards from today, one day at a time, while the earlier price is at most today's. The count is the span. This is correct and short to write.

The length of the backward count is the problem. If prices keep rising or stay equal, each call counts back through the whole history, so the total work over `n` calls is O(n²) in the worst case. At 10,000 calls that is at most about 5 × 10⁷ steps in all. The stack below does far less work and is the one to give.

## Keep a stack of runs

Keep a stack of pairs, each with a price and the span that price covers. From bottom to top, the prices get lower, so the top pair is the most recent run that is still open.

For a new price, start its span at 1. While the top price is at most today's, pop that pair and add its span to today's span. Those days are now covered by today's run, and any later price that can reach them also covers today's run, so they are never needed again. Then push today's price with its total span.

Walk through the first example, prices 4, 2, 5, 3, 4:

| Price | Popped (price, span) | Span | Stack after |
|---|---|---|---|
| 4 | none | 1 | (4, 1) |
| 2 | none | 1 | (4, 1), (2, 1) |
| 5 | (2, 1), (4, 1) | 1 + 1 + 1 = 3 | (5, 3) |
| 3 | none | 1 | (5, 3), (3, 1) |
| 4 | (3, 1) | 1 + 1 = 2 | (5, 3), (4, 2) |

The answers are 1, 1, 3, 1, 2.

Each price is pushed once and popped at most once, so `n` calls cost O(n) in total: O(1) amortized per call. The stack holds at most `n` pairs, so the space is O(n).
