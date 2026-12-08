## Pattern

A complete list has a known sum, or a known set of values, so the gap is what is left when the rest is taken away.

## Key insight

Values and their positions pair up. Anything that cancels in pairs leaves only the one value without a partner.

## Questions that lead there

1. If the list were complete, which values would it hold, and how many?
2. Does the order of the list matter to the answer?
3. What do you know about the value you're looking for compared with the largest value the range allows?
4. Could you combine every index and every value so that matching ones cancel?
5. What extra memory does a set cost, and do you need it?

## Traps

- **Forgetting that n can be the answer.** Ask: "What if the missing value is the largest one?" Let them run `missing-largest`.
- **Scanning sorted values but not checking zero.** Ask: "What is the first value you compare against?" Let them run `missing-zero`.
- **Trusting the list order.** Ask whether the answer depends on how the list is arranged. Let them run `scrambled-with-limit`.

## Prerequisites

- Arrays and a single pass over them.
- Sets for fast membership tests.
- Basic bitwise operations, or the idea that equal values cancel out.
