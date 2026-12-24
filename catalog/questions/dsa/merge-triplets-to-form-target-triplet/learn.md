## Pattern

Greedy: throw out every triplet that can never help, then keep the largest number in each spot.

## Key insight

A move never lowers a number. So a triplet above the target in any spot can never be used. The rest can all be merged safely, and they build the largest usable number in each spot. The answer is true exactly when those three numbers are the target.

## Questions that lead there

1. Show `question`. Make one move by hand. What happened to each number?
2. Can any move make a number smaller?
3. One triplet has the 5 we want, with a 7 in the second spot. What happens if we use it? Show `overshoot`, then step through it.
4. So which triplets can we never use, and which ones are safe?
5. With only safe triplets left, which one would you start from? Show `every-start`, then step through it.
6. What do you notice about where each start ends? Why does that happen?
7. So what is the least we need to remember while reading the list? Show `one-pass`, then step through it.
8. If the three numbers miss the target at the end, could some other order of moves still reach it?

## Traps

- **Looking for an exact match.** Ask: "Does the target have to be in the list already?" Let them run `exact-not-needed`.
- **Matching each spot on its own.** Ask: "What else comes along with the triplet that gives you the first number?" Let them run `one-overshoot-trap`.
- **Merging every triplet.** Ask: "What does the 6 do to the first spot?" Let them run `overshoot-ignored`.
- **Dropping triplets that equal the target in a spot.** Testing with `<` in place of `<=` throws away the numbers we need. Let them run `all-equal-target`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the largest value seen so far.
- Saying why it is safe to skip an item, at least informally.
