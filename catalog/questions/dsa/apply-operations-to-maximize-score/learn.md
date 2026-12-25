## Pattern

Counting how many blocks each number wins from how far it reaches on each side, then spending a limited number of operations on the largest numbers first.

## Key insight

A number keeps winning until its block takes in something that beats it. On the left a tie beats it; on the right only a higher prime score does. Any start it can use goes with any end, so it wins `starts × ends` blocks. A stack finds both stops in one pass each way, because a popped number can never stop anything again.

## Questions that lead there

1. Show `question`. What is the prime score of each number, and who wins the whole array?
2. How would you get the prime score of every number at once? Show `count-primes`, then step through it.
3. How many blocks are there for 100,000 numbers? What do you need to know about a block besides its winner?
4. What stops a number on its left? What stops it on its right, and why are the two rules different?
5. You know a number's starts and its ends. How many blocks does it win? Show `widen`, then step through it.
6. You have a few operations and these counts. Which number gets the first one, and why can that never hurt? Show `spend`, then step through it.
7. What input makes every scan long?
8. A number arrives with a higher prime score than an earlier one. Can the earlier one still stop anything later? Show `left-stops`, then step through it.
9. What must change when you walk from the other end? Show `right-stops`, then step through it.
10. What if a tie stopped both sides? Show `tie-lost`, then step through it.

## Traps

- **A tie stops both sides.** Then nobody wins a tied block. Ask: "When two numbers tie, which one wins the block that holds both?" Let them run `equal-scores-tie`.
- **A tie stops neither side.** Then two numbers claim the same block. Let them run `equal-scores-tie` again: it gives 245, not 175.
- **Index order.** Ask: "With one operation, which number should get it?" Let them run `index-order-trap`.
- **Repeated prime factors.** Ask: "Does 8 have more different primes than 6?" Let them run `repeat-factors`.

## Prerequisites

- A stack, and why each item is pushed and popped at most once.
- A sieve that counts the different primes of every number up to a limit.
- Fast powers under a modulo.
