## Add up every run

A run is fixed by its start and its end. Try each pair, add up the numbers between them, and count the run when the total is odd. This is correct, but a list of 100,000 numbers has about 5 billion runs. Adding each one from scratch is O(n³) time. Keeping a running total while the end moves right brings that to O(n²) time. Both use O(1) space.

## Count earlier totals by parity

Only the parity of a total matters. Take the running total after each number, and count the empty total before the first number as even.

For a run from the number after position `i` to position `j`, the total is the difference between the two running totals. That difference is odd exactly when the two running totals differ in parity.

So at each step, look at the parity of the current running total:

- If it is odd, every earlier even total pairs with it to make an odd run. Add the count of earlier even totals, then count this total as odd.
- If it is even, add the count of earlier odd totals, then count this total as even.

Walkthrough on `[2, 1, 4, 3]`. Start with even = 1 (the empty total) and odd = 0.

| Number | Running total | Parity | Add | Answer so far |
|---|---|---|---|---|
| 2 | 2 | even | 0 odd totals | 0 |
| 1 | 3 | odd | 2 even totals | 2 |
| 4 | 7 | odd | 2 even totals | 4 |
| 3 | 10 | even | 2 odd totals | 6 |

The walk makes one pass, so it takes O(n) time and O(1) space. The answer can pass 32 bits, so reduce it modulo 1000000007 as you go.
