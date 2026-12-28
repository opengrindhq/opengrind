## Pattern

Build the answer instead of searching for it. A palindrome is set by its top half, so finding the next palindrome means finding the next top half.

## Key insight

Each top half makes exactly one palindrome of that length, and a larger top half makes a larger one. So the answer has the top half of `x`, or that top half plus one.

## Questions that lead there

1. Show `question`. Why does 6 fail, and why does 8 fail?
2. How would you find `y` with no cleverness at all? Show `try-all`, then step through it.
3. Why is the first one found the smallest? What happens to the distance when the numbers get longer?
4. If I give you the first three bits of a six-bit palindrome, how much is left to choose?
5. What happens to the palindrome when its top half gets larger?
6. Show `mirror` at its start. Here `x` is 40. Which palindromes can we cross out without testing them?
7. Which top half should we try first? Step through the rest.
8. What does the same method give for 9? Is that allowed? Show `bump`, and stop once 9 is crossed out.
9. What is the next top half to try? Step to the end. Could a palindrome have been skipped?
10. What does adding one do to a top half of all ones? Show `no-room`, then step through it.

## Traps

- **Giving up after one copy.** Ask: "The copy landed below `x`. Does that mean there is no answer?" Let them run `mirror-too-small`.
- **Accepting x itself.** Ask: "Can y be zero?" Let them run `example-2`.
- **Copying the middle bit twice.** Ask: "With three bits, which bit has no partner?" Let them run `example-1`.
- **Adding one to the whole number and copying after that.** Ask: "What does 7 plus one look like in binary? How many bits does it have?" Let them run `example-3`.
- **Carrying past the first bit.** Ask: "Your top half is all ones and you add one. Does it still fit?" Let them run `all-ones-five`.

## Prerequisites

- Writing a number in binary, and reading one back.
- Adding one in binary, with a carry.
- What a palindrome is.
