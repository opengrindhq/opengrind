## Pattern

Counting walks on a small graph, one step at a time, with only ten numbers kept at each step.

## Key insight

How many numbers of length k end on a digit depends only on how many numbers of length k minus 1 end on the digits the knight can jump from. So ten counts are enough, and they are updated once per jump. The digit 5 has no jumps into or out of it, so its count drops to zero after the first digit.

## Questions that lead there

1. How many numbers of length 1 are there? Which digits can the knight reach from 1 in one jump?
2. If you know how many numbers of length k end on each digit, how do you get the same for length k plus 1?
3. Does the count for one digit need to remember where the number started, or only how many numbers end there?
4. Is there a digit that no jump lands on? What happens to its count?
5. How many updates do you need for length n, and why must each one be taken modulo a fixed number?

## Traps

- **Taking the modulus with the wrong number.** Ask: "Which number does the statement say to take the answer modulo?" Let them run `mod-trap`.
- **Forgetting that 5 has no jumps.** Ask: "From 5, where can the knight go? What does that do to the counts for a length of five?" Let them run `five-digits`.

## Prerequisites

- Counting paths in a small graph.
- Arithmetic modulo a prime.
