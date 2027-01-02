## Pattern

Sort, then a greedy scan that keeps one number: the first amount that can't be made yet.

## Key insight

Say every amount below `reach` can be made. A coin of at most `reach` leaves no amount out, and `reach` grows by that coin. A bigger coin can't help make `reach`. With the coins sorted, no later coin can either, so the scan stops and `reach` is the answer.

## Questions that lead there

1. Show `question`. Can you make 3 from these coins? Can you make 6?
2. When we put in one more coin, which amounts stay, and which are new?
3. How would you find the answer with no cleverness at all? Show `mark`, then step through it.
4. How many marks is that when the total is over a billion?
5. We only want the first amount that can't be made. What do we know about every amount below it?
6. Say the coins 1 and 2 are in, so 0 to 3 can be made. What does a 2 do? A 4? A 5? Show `one-more`, one row at a time.
7. So which coins are safe to take, and how far does `reach` move after each?
8. A coin is too big now. Could it fit later? What would have to come before it?
9. So in what order should we take the coins? When one is too big in that order, can a later one help?
10. Show `walk`, then step through it. Before each step, ask whether the coin is taken.
11. What is the answer when every coin is taken?

## Traps

- **Walking the coins in the order given.** Ask: "The 4 is too big now. Is it still too big after the four 1s?" Let them run `walk-blocked-by-big-first`.
- **Answering with the total plus one.** Ask: "Can every amount up to the total be made?" Let them run `gap-after-run`.
- **Refusing a coin equal to the first amount missing.** Ask: "Only 0 is made and the first coin is 1. Do you take it?" Let them run `one-coin-one`.
- **Starting the count at 0.** Ask: "How many amounts can you make with no coins?" Let them run `one-coin-too-big`.

## Prerequisites

- Arrays, sorting, and a single pass over a list.
- Sums of some of the items of a list, each used at most once.
- Saying why a greedy step is safe, at least informally.
