## Pattern

A line of positions, where each one is reachable from a range of earlier positions that moves along as you go.

## Key insight

A position is reachable when some reachable position lies a fixed distance range behind it. That range slides one step at a time, so each step adds one entry and drops one. A running count of reachable entries is enough.

## Questions that lead there

1. Which earlier positions could have brought you to position i?
2. As i moves on by one, how does that set of earlier positions change?
3. Do you need to know which positions are in the set, or only how many reachable ones there are?
4. What happens to the count when a reachable position leaves the range?
5. Where does the check that the landing cell holds a zero belong?

## Traps

- **Ignoring the shortest allowed jump.** Ask: "What is the shortest jump you may make?" Let them run `min-gap-trap`.
- **Landing on a one.** Ask: "Can you stand on a one?" Let them run `landing-trap`.
- **Always taking the nearest zero.** Ask: "What if the nearest zero leads nowhere?" Let them run `nearest-zero-trap`.

## Prerequisites

- Reachability on a line of positions.
- A running count that changes as a range slides.
