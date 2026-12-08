## Pair two calls, keep 1 to 40, draw again otherwise

One call to `rand7` gives seven equally likely values. Two calls give forty-nine equally likely pairs. Number the pairs as `x = 7 * (a - 1) + b`, which runs from 1 to 49.

Ten values cannot share forty-nine outcomes evenly, so some must go. Keep the outcomes 1 to 40: they make four full blocks of ten. Map each kept outcome to a final value with `(x - 1) % 10 + 1`. Every final value owns exactly four kept outcomes, so every value is equally likely.

If the pair is 41 to 49, throw it away and draw a new pair. Each attempt succeeds with probability 40/49, so an answer takes about 2.45 calls to `rand7` on average, and the time per answer is O(1) in expectation.

Take the pair `a = 6, b = 2`: `x = 7 * 5 + 2 = 37`, which is kept, and the answer is `(37 - 1) % 10 + 1 = 7`. With `a = 7, b = 5`: `x = 47`, which is redrawn.

Keeping 1 to 39 instead of 1 to 40 looks almost the same, but it gives the value 10 only three outcomes where the others get four.
