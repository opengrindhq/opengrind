## Pattern

Bit masks: build a number with a 1 only at the position you care about, then let AND, OR or XOR act on that position.

## Key insight

`1 << i` has its only 1 at position `i`. Against the 0s everywhere else, OR and XOR leave the digits of `n` alone. Against the 1s of `~(1 << i)`, AND leaves them alone too. So each operator changes bit `i` and nothing else.

## Questions that lead there

1. Show `question`. Which digit are we asked about, and what is it worth?
2. With no tricks, how would you change one binary digit of `n`? How much of `n` does that take apart?
3. Which number has a 1 at position `i` and 0 everywhere else? How would you build it from 1?
4. Look at one column. What does OR give when the second digit is 0? When it is 1? Ask the same for XOR and for AND.
5. So which operator sets a bit, and which flips it?
6. Clearing needs a 0 at position `i`. What should the other columns hold so that AND leaves them alone?
7. Show `bit-is-zero`, then step through it. Before each step, ask what the tinted column will hold.
8. Now the bit is 1. Which two results will be equal this time? Show `bit-is-one`, then step through it.
9. In `bit-is-one`, `n AND mask` is 4. What should the first answer be, and how do you get it?
10. How many ones are in `n`? What does taking 1 away do to the lowest one? Show `count-ones`, then step through it.

## Traps

- **Returning `n >> i` for the check.** Ask what sits to the left of the chosen bit after the shift. Let them run `high-bits-trap`.
- **Returning `n & mask` for the check.** Ask what that gives when bit 2 is set. Let them run `example-2`, which gives 4 in place of 1.
- **Clearing with XOR.** Ask what happens when the bit is already 0. Let them run `low-zero-bit`.
- **Setting by adding the bit's value.** Ask what happens when the bit is already 1. Let them run `high-bits-trap`.
- **Clearing with `n & mask`.** Ask which bits survive. Let them run `low-zero-bit`.

## Prerequisites

- Binary notation and what each position is worth.
- AND, OR, XOR and NOT on single digits.
- Left shift, as moving digits to higher positions.
