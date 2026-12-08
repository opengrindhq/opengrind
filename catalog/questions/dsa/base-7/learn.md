## Pattern

Changing the base of a whole number by splitting off one digit at a time.

## Key insight

In any base, the remainder after dividing by the base is the last digit. Removing that digit is a division. Repeating this gives the digits from the last to the first, so they must be reversed or built in the other order.

## Questions that lead there

1. How would you write 6 in base 7? And 7?
2. For 50, what is the remainder when you divide by 7? What number is left?
3. Why does the last number left over have to be less than 7?
4. A negative number has the same digits as its size. Where does the sign go?
5. What happens to zero?

## Traps

- **The sign.** Ask: "What does the statement say about negative numbers?" Let them run `negative-one`.
- **The last digit.** Ask: "When does your loop stop, and can the number left over be 7?" Let them run `seven-tail-trap`.

## Prerequisites

- Integer division and remainders.
- Place value: what each digit is worth in a base.
