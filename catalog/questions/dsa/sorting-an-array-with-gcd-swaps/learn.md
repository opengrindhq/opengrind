## Pattern

Union-find where values are linked by something they share. Join the shared things, here primes, and never compare two values. Then check each position against the sorted order.

## Key insight

Two values that share no divisor can still change places through a go-between. So values joined by any chain of swaps form a group, and a group can take any order among its positions. Two values share a divisor above 1 exactly when they share a prime, so primes build the groups. Sorting works when, at every position, the value there and the value that belongs there are in one group.

## Questions that lead there

1. Show `question`. Why may 14 swap with 6, but 6 not with 35? Which one swap puts this array in order?
2. At each position, would it be enough to ask whether the two values can swap directly? Show `direct-only`, then step through it.
3. It stopped at 9 and 10. What does 15 share with each of them? Show `go-between`, then step through it.
4. What did those three swaps change, and what did they leave alone?
5. So if a chain of swaps links many values, which orders can they take?
6. How would you find these groups with no cleverness at all? Show `every-pair`, then step through it.
7. How many pairs is that for 30,000 values?
8. If two values share a divisor such as 6, what smaller thing must they also share?
9. So where could all the multiples of 7 meet, without comparing them? Show `meet`, then step through it.
10. Stop where 14 is linked to its second prime. What happened to 4 and 21?
11. How do you store these groups in code? Show `join`, then step through it. Ask why the root moves, and not the prime itself.
12. The groups are ready. What must be true at each position? Show `check`, then step through it.
13. How do you get the primes of 30,000 values quickly?

## Traps

- **Checking only direct swaps.** Ask whether a third value could stand between the two. Let them run `chain-trap`.
- **Joining each value only to its smallest prime.** Ask which primes 10 ties together, and which 15 does. Did the code ever join them? Let them run `example-3`.
- **Pointing the prime itself, and not its root.** Ask what happens to the prime's old group. Let them run `example-3`.
- **Asking for one single group.** Values in different groups are fine if each position already gets a value from its own group. Let them run `sorted-primes`.
- **Building the list of smallest primes one short.** It must include the largest value. Let them run `one-value`.

## Prerequisites

- Greatest common divisor, and splitting a number into primes.
- A sieve, which marks the multiples of each prime.
- Groups kept with parents and roots.
