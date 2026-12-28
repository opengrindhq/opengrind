## Pattern

Substring matching with overlaps: search, count, and search again from just past where the last match began. Around it, one pass that keeps the best so far.

## Key insight

A match uses up only the position it starts at, not all of its letters. So the next search begins one position after that start, and a match that shares letters with the last one is still found.

## Questions that lead there

1. Show `question`. Does one string's count depend on any other string?
2. Take `banana` alone. How many times is `ana` in it, and at which positions does it start?
3. A built-in search gives you one match. How do you get the next one?
4. Where should the next search begin: after the match ends, or somewhere earlier?
5. Show `search-again`, then step through it. Stop when the second match in `banana` appears. Which letter do the two matches share?
6. Why is it safe to cross out the positions a search passed over?
7. You have a count for each string. What do you need to remember as you go? Show `keep-best`, then step through it.
8. `manana` has as many as `banana`. Which one do you return, and which comparison gives you that?
9. Your language can count a target in one call. Would that do? Show `built-in-count`, and ask for the right count of `banana` before the last step.
10. For strings of total length L and a target of m letters, how many letters can this compare?

## Traps

- **Going on after the end of a match.** The built-in count does this, and so does splitting on the target. Ask how many times two letters a fit in four. Let them run `overlap-trap`.
- **Replacing the best on a tie.** Ask which string came first. Let them run `example-2`.
- **Starting with no best string and a count of zero.** When nothing matches, that returns an empty string. Ask what the answer is when every count is zero. Let them run `no-match`.

## Prerequisites

- Searching a string for another one, from a given position.
- Keeping the best value seen while looping over a list.
