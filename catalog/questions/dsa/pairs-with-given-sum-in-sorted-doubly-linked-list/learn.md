## Pattern

Pair search in sorted values: find every pair whose sum hits a target.

## Key insight

Take the smallest and the largest value and add them. If the total is too big, the largest value can't pair with anything still in play, because even the smallest remaining value is too large with it. So it can be dropped. If the total is too small, the smallest value can't pair with anything left, so drop it. On a match, record the pair and drop both.

## Questions that lead there

1. If you tried every pair, how many would you check for 100,000 values?
2. Look at the first and last values. What does their total tell you against the target?
3. If that total is too big, could the last value still pair with some value you haven't ruled out? Why or why not?
4. So which value can you leave behind, and what is the next pair to check?
5. If the total is too small instead, which value is safe to leave behind?
6. After a match, could another pair still use either value? What does that mean for the next step?

## Traps

- **Pairing a value with itself.** The candidate keeps the markers moving until they cross, so a middle value gets added to itself. Ask: when the two markers land on the same value, what are you actually adding? Run `middle-self-trap`.
- **Moving the wrong marker.** The candidate moves the right marker when the total is too small, or the left one when it is too big. Ask: which way must the total move, and which end moves it that way? Run `powers-of-ten`.
- **Stopping at the first match.** The candidate returns as soon as one pair is found. Ask: could there be a second pair, and would the walk still find it? Run `one-to-ten`.

## Prerequisites

- Reading a sorted array from its ends inward.
- Adding two numbers and comparing the sum with a target.
- Explaining why dropping a value is safe, at least informally.
