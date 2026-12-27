## Pattern

Describe a huge product without building it. Keep a small number for each part the answer asks for: a count of tens, a decimal for the front, a remainder for the back.

## Key insight

The short form needs only the two ends of the product and two counts. A zero at the end needs one 2 and one 5, so the smaller count gives the zeros. A decimal that follows the product's size keeps its first digits. The last five digits never depend on anything further left.

## Questions that lead there

1. Show `question`. How would you do this by hand for 12 to 16?
2. The product of 1 to 10,000 has over 35,000 digits. Which parts of it does the short form need? Show `two-ends`, one part at a time.
3. What has to be inside a number for it to end in a zero?
4. 14 and 15 don't end in zero, but 14 × 15 does. Why? Show `pairs`, then step through it.
5. If you have many 2s and only one 5, how many zeros is that? What happens to the other 2s?
6. You need the first five digits, but not the rest. What can you do each time the product passes ten? Show `size-as-decimal`, then step through it.
7. How do you get the number of digits left from the tens set aside and the zeros?
8. To get the last five digits of a product, which digits of the two numbers matter? Show `last-five`, one part at a time.
9. Why must the 2s and 5s come out before you keep only five digits?
10. When exactly ten digits are left, what do you write? Show `dots-too-soon`, then step through it.

## Traps

- **Using the dots at exactly ten digits.** Ask: "How many digits would the dots hide?" Let them run `ten-digits-exact`.
- **Counting only the 5s.** Ask: "How many zeros does 5 on its own end in?" Let them run `lone-five`.
- **Forgetting the spare 2s.** Ask: "You took out more 2s than 5s. Where did the others go?" Let them run `twenty-factorial`.
- **Rounding the first five digits.** Ask: "The decimal goes on after the fifth digit. Should that change it?" Let them run `whole-range`.
- **Taking the last five digits with the zeros still there.** Ask: "What are the last five digits of a number that ends in six zeros?" Let them run `whole-range`.
- **Losing a 0 at the front of the last five.** Ask: "What does 2,701 look like in five digits?" No test catches this one. The range 1 to 18 does: its last five are 05728.

## Prerequisites

- Remainders, and why you can take the remainder after every multiplication.
- Prime factors of a number.
- Dividing by ten moves the decimal point one place.
