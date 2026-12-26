## Pattern

Greedy: go as far as you can before you add anything. Then use one division to count all of a gap's new rungs at once.

## Key insight

You must stop on every rung you are given, so each gap between two of them can be settled alone. Inside a gap, every climb but the last ends on a new rung. The last one ends on the rung already there. So the new rungs are the full climbs that end below it: `(gap - 1) // dist`.

## Questions that lead there

1. Show `question`. You stand on the ground. Can you reach the first rung in one climb?
2. If you must add a new rung, how high should it go? What do you lose by putting it lower?
3. What does placing new rungs one by one cost when the only rung is at 1,000,000,000 and `dist` is 1?
4. Can you ever skip a rung you are given? So can a new rung in one gap help another gap?
5. Show `four-gaps`, one line at a time. How many climbs does it take? How many new rungs?
6. A gap of 3 and a gap of 4 both need one new rung. Where does the last climb of each one end?
7. How do you count the full climbs that end below the next rung, with one division?
8. Why would one new rung fewer never be enough?
9. Show `walk`, then step through it. Before each step, say the gap and how many new rungs it needs.

## Traps

- **A new rung for every full climb.** Ask: "The gap is 4 and dist is 2. Where does the second climb end?" Let them run `single-tall-rung`, then show the every-climb picture.
- **One new rung for every tall gap.** Ask: "After the first new rung, can you reach the next rung yet?" Let them run `example-2`.
- **Forgetting the ground.** Ask: "Where are you standing before the first climb?" Let them run `single-tall-rung`.
- **A new rung when the gap is exactly dist.** Ask: "Is a climb of exactly dist allowed?" Let them run `every-step-equal-dist`.
- **Placing new rungs one by one.** Ask: "How many times does your loop run when the only rung is at 1,000,000,000 and dist is 1?" In Python, let them run `tallest-rung-unit-dist`. A faster language may still pass it, so ask for the cost too.

## Prerequisites

- Walking a list while remembering the previous value.
- Integer division, which drops the remainder.
