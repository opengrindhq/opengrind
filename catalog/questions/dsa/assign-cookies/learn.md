## Pattern

Matching two lists by size, where the order you feed things in decides the result.

## Key insight

Once both lists are sorted, only the least demanding waiting child matters for the next cookie. A cookie too small for that child is too small for every waiting child, so it can be set aside. A cookie big enough for that child should go to them.

## Questions that lead there

1. Which child is the easiest to satisfy? Which cookie is the easiest to give away?
2. If the smallest cookie can't satisfy the easiest child, can it satisfy anyone?
3. If it can satisfy the easiest child, why is giving it to them safe?
4. What happens to the order you visit the children in, if you don't sort them?
5. How many times do you need to look at each cookie?

## Traps

- **Giving each child the first cookie that fits in the list.** Ask: "Which cookie does the first child take, and what is left for the second?" Let them run `big-cookie-first`.
- **Demanding a strictly bigger cookie.** Ask: "Does a cookie the same size as the need satisfy the child?" Let them run `one-child-equal-cookie`.

## Prerequisites

- Sorting a list of numbers.
- Walking two indexes through sorted data in a single pass.
- Saying why a greedy choice is safe, at least informally.
