## Pattern

A greedy pass over fixed pairs. A rule about even lengths shows which characters must match, so each pair is settled on its own.

## Key insight

Every piece has an even length, so a cut always has an even number of characters before it. Positions 0 and 1 are never cut apart, nor are 2 and 3, and so on. Each such pair must end up equal, and a pair that differs costs exactly one flip. Once all pairs are equal, pieces of length 2 already work.

## Questions that lead there

1. Show `question`. What are the two ways to cut four characters into even pieces?
2. How would you find the answer by trying every cut? What happens to the number of cuts as the string grows?
3. What is the shortest piece allowed? Where can the first cut fall?
4. Show `cuts`. Read down the columns for positions 0 and 1. What do you notice in every row? Which other positions behave the same way?
5. Why can no cut fall between positions 2 and 3?
6. So what must be true of those two characters in any beautiful string?
7. Now say every pair is equal. Can you always cut the string, whatever the digits are?
8. Show `pairs`, then step through it. Before each step, ask whether this pair needs a flip, and whether an earlier flip could have helped it.
9. Why can't fewer flips work?

## Traps

- **Making the whole string one digit.** Ask: "Must two pieces hold the same digit?" Let them run `example-1`. This counts 2, not 0. Then show the picture where the whole string is one digit.
- **Starting the pairs at position 1.** Ask: "Which piece does position 0 belong to then, and how long is it?" Let them run `shifted-pairs-trap`, then show the picture that starts one position late.
- **Comparing every character with the next one.** Ask: "Can a cut fall between positions 1 and 2?" Let them run `four-mismatch-blocks`: this counts 3, not 2.
- **Stopping one pair early.** A loop that ends before the last pair reads nothing in a string of length 2. Let them run `min-length-mismatch`.

## Prerequisites

- Reading a string by position.
- A loop that moves two positions at a time.
- Even and odd numbers: a sum of even lengths is even.
