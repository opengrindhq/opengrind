## Pattern

Read a fraction's digits one at a time by doubling, so that the next digit is always in the ones place.

## Key insight

Doubling a binary fraction moves every digit one place left. The next digit is 1 exactly when the doubled number reaches one.

## Questions that lead there

1. Show `question`. What is each digit after the point worth?
2. Is 1/2 part of 0.3125? Is 1/4? How can you tell?
3. If 1/4 fits and you skip it, can the smaller places make up for it?
4. What do you do with the rest of the number? Show `each-place`, then step through it.
5. How many digits fit in 32 characters, once `0.` is there?
6. In decimal, what does multiplying by ten do to the digits? What does doubling do in binary? Show `shift`, then step through it.
7. So how can you read the first digit without trying any place?
8. What must you take away before you go on, and when? Show `double-up`, then step through it.
9. When do you stop? What does it mean if something is still left after the last digit that fits?

## Traps

- **Testing with `>` instead of `>=`.** Ask what 0.5 doubled is, and what its first digit should be. Let them run `half`.
- **Allowing 32 digits, or 31.** Ask them to count the characters of the whole answer. Let them run `one-past-limit`.
- **Returning the digits without checking what is left.** Ask whether the digits add up to exactly 0.1. Let them run `example-2`.
- **Always writing 30 digits.** Ask what the answer for 0.75 looks like when the loop goes on after nothing is left. Let them run `example-1`.
- **Forgetting zero.** Ask what the loop writes for 0. Let them run `example-3`.

## Prerequisites

- Binary digits and what each place is worth, for integers.
- A loop with two reasons to stop.
