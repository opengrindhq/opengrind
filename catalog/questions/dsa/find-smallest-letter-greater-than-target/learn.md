## Pattern

Binary search for an edge, not for a value. In a sorted list, a yes-or-no question whose answer changes at most once can be settled by halving.

## Key insight

Ask "does this letter come after the target?" along the sorted list. The answers go from no to yes at most once. So one look at the middle settles a whole side, and the first yes is the answer. If there is no yes, the answer wraps to the first letter.

## Questions that lead there

1. Show `question`. Which letter do we want, and why isn't it the h?
2. What would you do with no cleverness at all? Show `scan`, then step through it. How many places does one look rule out?
3. How many looks could that take for 10,000 letters?
4. Show `one-change` with the letters only. Say "after" or "not after" for each one. How many times does your answer change?
5. Show the two colours, then the first blue letter. If I tell you one letter is orange, what else do you know? And if it is blue?
6. So which letter should we look at first? Show `halve`, then step through it.
7. The middle is blue. Can we cross out its own place too? And when it is orange?
8. When do we know the search is over?
9. What if no letter comes after the target? Show `wrap`, then step through it. Why does high start one past the end, and how do we get from there to the first letter?

## Traps

- **Accepting the target itself.** Ask: "Does d come after d? Which way should that look send you?" Let them run `equal-letter-trap`.
- **Forgetting the wrap.** Ask where low ends when every letter is orange, and what is stored there. Let them run `past-end-trap`.
- **Starting high at the last index.** Ask which place the search could then never end on. Let them run `past-end-trap`.
- **Moving high past the middle.** Ask: "The middle is after the target. Could it be the very first one?" Let them run `example-4`.

## Prerequisites

- Sorted lists, and comparing letters by their place in the alphabet.
- Integer division, for a middle that is rounded down, and the remainder, `%`.
- A loop that ends when two positions meet.
