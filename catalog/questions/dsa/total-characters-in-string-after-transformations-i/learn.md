## Pattern

Dynamic programming on what one item turns into: store the answer for one z after every number of steps, then read every letter's answer from that list.

## Key insight

A z splits into an a and a b, and each of them is a z again later with fewer steps left. So the length one z reaches is the sum of two lengths already worked out, 26 and 25 places back.

## Questions that lead there

1. Show `question`. Which letters make the string longer in one step?
2. How would you get the answer with no cleverness at all? Show `rewrite`, then step through it.
3. Did any letter need to know what was beside it?
4. How long could that string get after 100,000 steps?
5. Take one z alone. What is it after one step, and when is each of those two letters a z again?
6. For how many steps does it stay two letters?
7. Give that z 26 steps. How many steps are left when its a is a z again? And its b? Show `one-z`, then step through it.
8. Now take a j with 28 steps. When does it start to behave like a z? Show `add-up`, then step through it.
9. What if a letter doesn't have enough steps to become a z? Show `too-far`, then step through it.

## Traps

- **Counting only the first z letters.** Ask: "What happens to the a and b a z leaves behind, or to a letter close to z?" Let them run `late-climb`.
- **Forgetting that the split takes a step.** Reading 25 and 24 places back makes the second split come too early. Let them run `z-splits-again`.
- **Counting 26 steps from a to z.** An a needs 25, and a z needs none. Let them run `single-z`.
- **Reading the list for a letter that never becomes z.** The steps left are below zero. In Python that reads from the end of the list without an error. Let them run `all-m-no-split`.
- **Taking the modulus only at the end.** In a language with fixed-size integers the numbers overflow first. Let them run `random-letters`.

## Prerequisites

- Counting letters in an array of 26.
- Filling a list from its earlier numbers.
- Taking a modulus after each addition.
