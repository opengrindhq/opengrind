## Pattern

Build the answers from their parts, instead of testing every value. It works here because the parts are few.

## Key insight

Every answer is one power of x plus one power of y, and only a few powers fit under the bound. So add every power of x to every power of y. Keep the sums within the bound, and let a set drop the repeats.

## Questions that lead there

1. Show `question`. Pick a value, such as 6. How would you check whether it counts?
2. What is left after you take a power of 5 away? What must that be?
3. Show `every-value`, then step through it. How many tests found nothing?
4. How many tests is that when the bound is a million?
5. How many powers of 2 are there up to 9? And up to a million? Show `few-powers`, then step through it.
6. If a value counts, where must its two parts come from?
7. So how could you find every answer without testing any value? Show `combine`, then step through it.
8. Two cells both make 9. How many times should 9 be listed?
9. What happens in the code that lists the powers when the base is 1?

## Traps

- **A base of 1.** Ask: "What do you get when you keep multiplying by 1?" A loop with no stop for it never ends. Let them run `base-one-both`.
- **Repeats.** Ask: "Can two cells of the grid hold the same sum?" Let them run `equal-bases`.
- **Matching exponents.** Ask: "Must the two exponents be equal?" Let them run `mixed-exponents`.
- **The bound itself.** Ask: "Is a sum equal to the bound too large?" Let them run `exact-bound`.

## Prerequisites

- Powers of a number, and why any base to the power 0 is 1.
- Two loops, one inside the other.
- A set, which keeps one copy of each item.
