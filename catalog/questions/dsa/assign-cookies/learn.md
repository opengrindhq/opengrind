## Pattern

Greedy matching of two lists by size: sort both, then walk them together.

## Key insight

With both lists sorted, each cookie needs comparing with one child only: the waiting child who needs least. A cookie too small for that child is too small for everyone waiting. A cookie that fits should go to them, since every later cookie is at least as big.

## Questions that lead there

1. Show `question`. Which cookies could the child who needs 4 take? Which would you give them?
2. What if each child takes the first cookie that fits? Show `first-fit`, then step through it. Which cookie was wasted, and on whom?
3. So which cookie should a child take? Show `smallest-fit`, then step through it.
4. How many pairs did that look at? How many is it for 30,000 children and 30,000 cookies?
5. Now sort the cookies too. If the smallest cookie can't feed the child who needs least, can it feed anyone?
6. If it can feed that child, why is it safe to give it to them?
7. So how many children does each cookie need comparing with? Show `walk`, then step through it.
8. In the last step, why does the child who needs 9 go without?
9. What should happen when cookies are left but every child is fed?

## Traps

- **Giving each child the first cookie that fits.** Ask: "Which cookie does the first child take, and what is left for the second?" Let them run `big-cookie-first`.
- **Demanding a strictly bigger cookie.** Ask: "Does a cookie the same size as the need satisfy the child?" Let them run `one-child-equal-cookie`.
- **Moving to the next child when a cookie is too small.** Ask: "Could the next cookie still feed this child?" Let them run `example-4`, where the first cookie is too small and the second fits.
- **Reading past the last child.** Ask what the code compares with once every child is fed. Let them run `equal-children-and-cookies`.

## Prerequisites

- Sorting a list of numbers.
- Walking two positions through sorted lists in a single pass.
- Saying why a greedy choice is safe, at least informally.
