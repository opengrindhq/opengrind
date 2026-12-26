## Pattern

A running XOR from the front of the array, with two notes for each value of it: how many cuts had it, and what those cut numbers add up to.

## Key insight

A part's XOR comes from the two cuts around it, and both parts share the middle cut, so it cancels. The parts are equal exactly when the two outer cuts hold the same running XOR. Every cut between them is then a valid middle, so one matching pair counts several triples.

## Questions that lead there

1. Show `question`. What is the XOR of each part here? Does this triple count?
2. How would you count them all with no cleverness? Show `every-triple`, then step through it.
3. Look at the full grid. What do you notice about each row?
4. What does any value XORed with itself give?
5. A cut holds the XOR of everything before it. How do two cuts give the XOR of the part between them? Show `cut-lookups`, then step through it.
6. Write both parts as cuts. Which cut is in both? Show `middle-cancels`, then step through it.
7. So what must be true of the two outer cuts? Does the middle cut matter?
8. If a start at cut 1 matches an end at cut 5, how many middle cuts are there?
9. If two starts match the same end, how can you add up their middles without visiting each start?
10. What two notes do you need to keep for each running XOR? Show `matching-cuts`, then step through it.

## Traps

- **One triple per matching pair.** Ask: "The outer cuts match. How many places can the middle cut go?" Let them run `trap-pairs-only`.
- **Only the nearest match.** Ask: "If two earlier cuts hold the same running XOR as this one, how many starts are there?" Let them run `trap-latest-only`.
- **Counting the end cut as a middle.** Ask whether the second part would still have a value in it. Let them run `two-equal`.
- **Leaving out cut 0.** Ask which cut a part starting at the first value begins from. Let them run `example-2`.

## Prerequisites

- XOR of two numbers, and why a number XORed with itself is 0.
- Arrays and a single pass over them.
- A hash map from a key to a number.
