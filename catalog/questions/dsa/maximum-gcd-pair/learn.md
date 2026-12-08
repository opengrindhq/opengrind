## Pattern

Search the answer from the top down, and count how many elements fit each candidate.

## Key insight

If two elements are both multiples of `d`, their GCD is at least `d`. So the largest `d` that has two multiples in the array is the answer. Counting multiples is fast when values are bounded.

## Questions that lead there

1. Write the brute force out loud. How many pairs are there for 10,000 elements?
2. Do the two largest values have to share a large factor?
3. If two elements share a factor `d`, what can you say about their GCD?
4. So which candidate should you test first, and when can you stop?
5. For one candidate, how could you count its multiples without comparing every pair?

## Traps

- **Taking the two largest values.** Ask whether big numbers must share a big factor. Let them run `top-two-trap`.
- **Dropping duplicate values.** Ask whether two equal elements at different positions are a valid pair. Let them run `distinct-values-trap`.
- **Only checking neighbours.** Ask whether the best pair has to be next to each other. Let them run `adjacent-trap`.

## Prerequisites

- Greatest common divisor, and how to compute it.
- Counting values with an array or a map.
- Multiples of a number, and stepping through them.
