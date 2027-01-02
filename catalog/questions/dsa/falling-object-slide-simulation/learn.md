## Pattern

Simulation that jumps from one event to the next, instead of moving one small step at a time.

## Key insight

Nothing happens to the object between two props. The next prop it meets is the highest one below it at its current x, so go straight there.

## Questions that lead there

1. Show `question`. The object is at x = 7. Which props are straight under it?
2. With no cleverness at all, how would you follow the fall? Show `unit-drops`, then step through it.
3. In how many of those steps did something happen? How many steps could there be with heights up to 10,000?
4. What changes about the object while it falls between two props?
5. So which prop could you jump to straight away? Two props are under it. Which one does it meet first?
6. Where is the object after the slide? Show `landings`, then step through it.
7. A prop is slanted. How do you work out its height at the object's x?
8. How do you find the right prop with one pass over the list? Show `scan`, then step through it.
9. The object has just left a prop, and their heights are now equal. How does the code avoid landing there again?
10. Why must this stop? How many times can one prop be landed on?

## Traps

- **Landing on the lowest prop.** Ask: "Which one does the object touch first?" Let them run `lowest-prop-trap`: it returns 6, and the answer is 0.
- **Always sliding to the right end.** The lower end can be the left one. Let them run `single-hit-left`: it returns 6, and the answer is 0.
- **Allowing a prop at the object's own height.** The object lands on the prop it just left, again and again. Let them run `example-1`: it never ends.
- **Leaving out the two ends of a prop.** A prop covers its end x values too. Let them run `value-limits-corner`: it returns 10000, and the answer is 0.

## Prerequisites

- Loops over a list, keeping the best item so far.
- The height of a slanted line at a given x.
- Comparing two fractions by cross-multiplying.
