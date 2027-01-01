## Pattern

Digit DP: walk the bits of a bound, remember only how much of the pattern the bits end with, and count the free bits in advance.

## Key insight

Put a 0 where the bound has a 1, and every bit after it is free. How many of those numbers match depends only on how many bits are free, whether 101 has already appeared, and if not, how much of it the bits end with.

## Questions that lead there

1. Show `question`. How would you check one number? Is 5 a match? Is 4?
2. What is the simplest way to count them all? Show `each-number`, then step through it.
3. How many numbers is that when `high` is a trillion?
4. If you could count the matches from 0 up to any number, how would you get the count from `low` to `high`?
5. Read a number's bits from the left. What must you remember about them to spot 101? Show `endings`, one stage at a time.
6. The bits end in 10 and the next bit is 0. Where are you now, and why?
7. Say three bits are still free. The first is a 0 or a 1. What does each choice leave you to count? Show `free-bits`, then step through it.
8. The bound is 22, which is 10110. Put a 0 in place of its first 1. What can the other four bits be?
9. Which numbers are in that block, and where is their count already written? Show `blocks`, then step through it.
10. Where the bound has a 0, why is there nothing to split off?
11. After the last bit, which number is in no block yet?

## Traps

- **Leaving out the bound itself.** Ask: "Your blocks hold only smaller numbers. Who checks the bound?" Let them run `single-hit`.
- **Staying at 10 after another 0.** Ask what the last three bits are then. Let them run `hundred`, which is 1100100 in binary.
- **Forgetting that 101 was already found.** Ask whether a later bit can undo it. Let them run `one-thousand`, which is 1111101000 in binary.
- **Subtracting one number too many.** The second count must stop just below the low end, or the low end itself is taken away. Let them run `five-to-seven`.

## Prerequisites

- Reading a number in binary, and testing one bit with a shift.
- Filling a table where each row uses the row before it.
