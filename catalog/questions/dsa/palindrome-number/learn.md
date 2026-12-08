## Pattern

Compare the number with its own reflection, working inward from both ends. Half the work is enough.

## Key insight

You do not need the whole reversed number. Peel digits off the end and build the reversed half. When the built half is at least the leftover part, you have met in the middle. For an odd number of digits, the middle digit is the one thing you can ignore.

## Questions that lead there

1. What is the cheapest way to compare two digits from opposite ends?
2. Why would a negative number never match?
3. What goes wrong with a number that ends in zero, like 2000? What does its reversed form look like?
4. If you build the reversed half, when do you stop?
5. How do you treat the middle digit of an odd-length number?

## Traps

- **Odd length.** Ask: "What happens to the middle digit of 12321?" Let them run `odd-middle`.
- **Trailing zero.** Ask: "Could a number ending in zero read the same both ways?" Let them run `trailing-zero`.
- **Negatives.** Ask: "Where does the minus sign go when you read backwards?" Let them run `negative-nine`.

## Prerequisites

- Division and remainder on integers.
- Reading a loop that stops at a condition, and checking the boundary by hand.
