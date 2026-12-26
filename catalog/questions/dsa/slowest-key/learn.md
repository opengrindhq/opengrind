## Pattern

One scan that keeps the best press so far. How long a press lasts is the gap between two neighboring release times.

## Key insight

A press that loses once can never be the answer, because the press that beat it is still there. So the best so far is the only press to remember. A longer press wins, and in a tie the larger letter wins.

## Questions that lead there

1. Show `question`. The list says when each key was released. How long did the first `b` last, and how did you work it out?
2. When does the first press start? So how long does it last?
3. The key `a` is pressed twice. Do we add its two presses together, or look at each one alone?
4. You could write down every press and sort. Show `sort-pairs`, then step through it. Why does `y` end up before `a`?
5. Sorting puts every press in order. How much of that order does the question need?
6. Once a press has lost to another, can it still be the answer? Why not?
7. So what do you need to remember as you read the presses?
8. Show `scan` at its start, then step through it. Before each step, ask: will this press reach past the purple stretch?
9. Show `tie`. At the last step the press ends exactly at the edge of the purple. Which key stays, and what rule says so?
10. Show `tie-ignored`. This version replaces the best only with a longer press. What does it return, and why is that wrong?
11. Show `totals`. This version adds up the presses of each key. Which key does it return, and which single press was longer?

## Traps

- **Ignoring a tie.** Ask: "What happens when an equally long press has a larger letter?" Let them run `tie-breaker-second-larger`.
- **Letting the later press win a tie.** Ask: "Does it matter which press came first?" Let them run `example-2`.
- **Adding up the presses of one key.** Ask: "Does the question ask about a key, or about one press?" Let them run `sum-durations-trap`.
- **Forgetting the first press.** Ask: "What came before the first release?" Let them run `first-key-longest-trap`.

## Prerequisites

- Looping over a list and keeping the best so far.
- Reading two lists at the same position.
- Comparing two letters by their place in the alphabet.
