## Pattern

Each answer splits into a part built from the left and a part built from the right. Two walks can build both parts without starting over at each position.

## Key insight

The product of everything except position i is the product of everything before i times the product of everything after i. A walk from the left can collect the first part at every position, and a walk from the right can fold in the second part with one running value.

## Questions that lead there

1. For one position, what does its answer depend on?
2. If you computed the answer for every position separately, how much work would it be for 100,000 values?
3. Can you collect everything before each position in a single walk?
4. Why can't you simply divide the total by each number? What happens with a zero?
5. Once the left parts are in the answer, what does a walk from the right need to carry?

## Traps

- **Dividing by the total.** Ask what the division does when a number is zero. Let them run `one-zero-middle`.
- **Treating one zero as zeroing every answer.** Ask which position keeps a value when there is exactly one zero. Let them run `one-zero-middle`.
- **Counting a number in its own product.** Ask whether the answer for position i should include nums[i]. Let them run `typical-mix`.

## Prerequisites

- Prefix and running products, and what a running value holds after each step.
- Multiplying by a value without division, and why that matters for zeros.
