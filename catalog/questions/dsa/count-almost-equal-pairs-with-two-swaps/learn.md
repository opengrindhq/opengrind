## Pattern

A hash map from a value to the earlier numbers that can become it, filled while walking the list once.

## Key insight

Each number has a short list of values: itself and its one-swap results. Two numbers can be made equal exactly when their lists share a value. So look up a number's own values, and only the earlier numbers that matter turn up.

## Questions that lead there

1. Show `question`. Can 120 and 201 be made equal? Which number did you swap?
2. Take one number on its own. What can it become with one swap, or none? Show `one-swap`, then step through it.
3. What does 120 become when its first and last digits change places?
4. At most how many values is that for a seven-digit number?
5. You have the lists of two numbers. How do you tell whether the pair counts? Show `every-pair`, then step through it.
6. 120 and 201 have three values in common. How many pairs is that?
7. How many pairs is that for 5,000 numbers, and how many of them share nothing?
8. Turn it round. If you start from a value, which numbers would you want to find there?
9. When should a number join the table: before it looks, or after? Show `shared-value`, then step through it.
10. 21 meets 201, which has come up twice. How many pairs does that add?

## Traps

- **One swap on one number only.** Ask: "Could both numbers move and meet in the middle?" Let them run `two-swaps-trap`.
- **Counting a shared value, not a shared number.** One earlier number can turn up in several rows. Let them run `example-4`: counting in every row gives 13, not 6.
- **Counting an equal earlier number once.** Keep how many times each has been seen. Let them run `repeated-groups`.
- **Leaving the number itself out of its list.** Then a number already at the meeting value is missed. Let them run `all-equal-triple`.
- **Checking only that the digits are the same.** Some orders are more than one swap each apart. Let them run `seven-digit-family`.
- **Comparing swapped digits as text.** Then 01 and 1 look different. Let them run `zero-digit-pair`.

## Prerequisites

- Hash maps and sets.
- Turning a number into its digits and back.
