## Pattern

Greedy on bits: judge each position by what it is worth, take the best ones first.

## Key insight

A set bit of `x` is a match where `num1` has a 1, and it lowers the XOR by what the position is worth. Where `num1` has a 0 it is extra, and it raises the XOR by the same amount. Positions don't affect each other. So match the highest set bits of `num1` first, and put extra set bits in the lowest positions where `x` has a 0.

## Questions that lead there

1. Show `question`. How many set bits does `x` need, and what would you return if that rule were not there?
2. How would you do it by trying every `x`? How many values is that?
3. What does XOR give where two bits are equal, and where they differ?
4. Show `choices`, then step through it. Why do 1 and 2 raise the XOR, while 4 and 8 lower it?
5. Which of the four is best, and what does that say about the order of the matches?
6. Say `x` starts as a copy of `num1` and has too many set bits. Which one would you clear? Show `adjust`, then step through it.
7. Now say `num1` has too few 1s to match. Where should the extra set bits go?
8. Show `place`, then step through it. Where does pass one stop helping, and what does pass two do to the XOR?
9. What if pass two went from the left? Show `fill-high`, then step through it.

## Traps

- **Matching the lowest set bits first.** Ask how much each match takes off the XOR. Let them run `msb-priority-trap`.
- **Putting extra set bits high.** Ask what each extra set bit adds to the XOR. Let them run `extra-bits-placement-trap`.
- **Stopping after the matches.** Ask what happens when num2 has more set bits than num1. Let them run `single-bit-num1-num2-has-more`.
- **Looking for free positions only inside num1.** Ask what x is when num1 is 1 and num2 has many set bits. Let them run `value-limits-one`.

## Prerequisites

- Binary numbers, and what a 1 at each position is worth.
- Bitwise AND, OR and XOR, and shifting left.
- Counting the set bits of a number.
