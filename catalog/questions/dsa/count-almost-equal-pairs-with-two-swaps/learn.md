## Pattern

A hash map from a value to the earlier numbers within one swap of it, filled while walking the list once.

## Key insight

A swap can be undone, so two swaps in total always pass through a value within one swap of both numbers. It doesn't matter which number took the swaps. Write all numbers equally wide, with zeros in front, and give each a short list: itself and its one-swap results. Two numbers can be made equal exactly when their lists share a value. So look up a number's own values, and only the earlier numbers that matter turn up.

## Questions that lead there

1. Show `question`. Can 120 and 201 be made equal? Which number did you swap?
2. 1200 becomes 12 with two swaps. What is it after the first swap, 0210? How many swaps is that from 0012?
3. What goes wrong if you write 12 without the zeros in front?
4. Take one number on its own, written equally wide. What is within one swap of it? Show `one-swap`, then step through it.
5. What does 120 become when its first and last digits change places?
6. At most how many values is that for a seven-digit number?
7. You have the lists of two numbers. How do you tell whether the pair counts? Show `every-pair`, then step through it.
8. 120 and 201 have three values in common. How many pairs is that?
9. How many pairs are there for 5,000 numbers, and how many of them share nothing?
10. Turn it round. If you start from a value, which numbers would you want to find there?
11. When should a number join the table: before it looks, or after? Show `shared-value`, then step through it.
12. 21 meets 201, which has come up twice. How many pairs does that add?

## Traps

- **One swap in total.** Ask: "Could a second swap make them meet in the middle?" Let them run `two-swaps-trap`.
- **One swap for each number.** Both swaps may be on the same number, and 12 has no zeros of its own to swap. Let them run `both-swaps-on-one`.
- **Counting a shared value, not a shared number.** One earlier number can turn up in several rows. Let them run `example-4`: counting in every row gives 16, not 6.
- **Counting an equal earlier number once.** Keep how many times each has been seen. Let them run `repeated-groups`.
- **Leaving the number itself out of its list.** Then equal one-digit numbers have no value in common. Let them run `all-equal-triple`.
- **Checking only that the digits are the same.** Some orders are more than two swaps apart. Let them run `seven-digit-family`.

## Prerequisites

- Hash maps and sets.
- Turning a number into its digits and back.
