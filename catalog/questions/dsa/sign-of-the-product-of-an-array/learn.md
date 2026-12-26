## Pattern

One pass that keeps only what decides the answer: here, a count of negatives and a stop at zero, never the product.

## Key insight

A number's size never affects the sign of the product. A positive number leaves the sign alone, a negative one changes it, and a zero makes the product 0 for good. So the answer is 0 if there is a zero, and otherwise depends on whether the count of negatives is even or odd.

## Questions that lead there

1. Show `question`. What would you do first, with no cleverness at all?
2. Show `grow`, then step through it. At which numbers does the minus sign come or go?
3. What did 50 change, and what did it leave alone? What about -1?
4. How many digits could the product of a thousand numbers have? Do we need any of them?
5. Say the product so far is negative. What does a positive number do to its sign? What does a negative one do?
6. Show `sides`, then step through it. Before each step, ask which side the product goes to.
7. After two negatives, which side are you on? After three?
8. What if one of the numbers is 0? Show `zero`, then step through it. Why is the last number never read?

## Traps

- **Forgetting the zero.** Ask what the product is when one of the numbers is 0. Let them run `zero-in-middle`.
- **Letting the product wrap around.** Ask what happens to a running product in a 32-bit integer. In C++ or Java, let them run `large-twos` with an int product.
- **Returning -1 at the first negative.** Ask what the second negative does. Let them run `two-minimums`.

## Prerequisites

- Looping over an array and keeping a count.
- Multiplying by a negative number changes the sign.
- Telling an even number from an odd one with the remainder after dividing by 2.
