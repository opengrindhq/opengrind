## Pattern

One pass over the list, looking up each dish's possible partners among the scores already seen, with a count for each score.

## Key insight

A good sum is one of only 22 powers of two, since no sum is above 2^21. Each power leaves a dish exactly one partner score: the power minus its own. So 22 lookups settle every pair that ends at this dish.

## Questions that lead there

1. Show `question`. Which pairs here add up to a power of two?
2. How would you count them all with no cleverness? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 dishes?
4. Take the 10. If the sum has to be 16, what must its partner score? What if it has to be 32?
5. Scores go up to 2^20. What is the largest sum two dishes can make, and how many powers of two is that to try?
6. How could you tell how many earlier dishes have a given score, without scanning back?
7. Show `partners`, then step through it. At the last step, why does one lookup find two meals?
8. In that picture, why is the pair of two 6s crossed out without ever being added up?
9. Should a dish join the table before or after it asks for its partners? Try it on two dishes that both score 2.

## Traps

- **Remembering each score once.** Ask: "If three dishes share a score, how many earlier dishes can the third one pair with?" Let them run `triple-twins`.
- **Stopping the powers at 2^20.** Ask: "What is the largest sum two scores can make?" Let them run `power-limit-pair`.
- **Counting the dish before it asks.** Ask: "Could a dish find itself?" Let them run `twin-pair`.
- **Taking 0 for a power of two.** The one-bit test alone lets a sum of 0 through. Let them run `two-zeros` on the version that checks every pair.
- **Forgetting the remainder.** Ask how many good meals 100,000 equal dishes can make. Let them run `all-equal-big`.

## Prerequisites

- Lists and a single pass over them.
- Reading and updating a count in a dictionary or map, and what a lookup costs.
- Powers of two, and what one looks like in binary.
