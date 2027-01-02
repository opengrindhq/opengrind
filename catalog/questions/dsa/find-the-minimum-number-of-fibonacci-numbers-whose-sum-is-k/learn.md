## Pattern

Greedy: take the largest piece that fits, once you can say why no shortest sum needs to leave it out.

## Key insight

Two swaps turn any shortest sum into one with no neighbours and no repeats. Picked that way, the smaller numbers always fall short of the largest one that fits. So that number must be in the sum.

## Questions that lead there

1. Show `question`. How could you make 12 from these numbers, and can you find a shorter way?
2. Suppose the last number you added was 5. What is left to work out?
3. How would you use that to answer every amount from 1 up to 12? Show `every-amount`, then step through it.
4. How many boxes is that when `k` is a billion?
5. Show `swaps` with its first strip only. What could replace the 5 and the 3 beside it? Show the next strip.
6. Now there are two 2s. Can you swap them for two different numbers with the same total? Show the third strip.
7. So what can one shortest sum always look like?
8. Keep to that shape and leave out the 8. How far can 1, 2, 3 and 5 reach? Show the last strip.
9. What does that say about the 8 when 12 is left? Show `largest-first`, then step through it.
10. After taking 8, could a 5 still fit? Why not?

## Traps

- **Taking only numbers strictly below what is left.** Ask what the code does when what is left is itself a Fibonacci number. Let them run `three-is-fib`, which should return 1.
- **Guessing that two numbers are always enough.** Ask for the fewest that make 20. Let them run `twenty`, which needs three.
- **Filling a box for every amount.** It is correct, but ask how many boxes `largest-limit` needs.
- **Trusting the largest-first rule without a reason.** Ask for the fewest coins that make 6 with coins 1, 3 and 4. The rule takes three coins, and two are enough.

## Prerequisites

- Building the Fibonacci sequence with a loop.
- Arrays, and an index that moves through one.
- Basic logarithms, for the cost.
