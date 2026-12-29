## Pattern

Recursion that keeps its answers, where each value has only a few ways to go on.

## Key insight

Division never raises the value, so at or below `y` only adding helps. Above `y`, five steps before dividing by 5 do the work of one step after it. So the only divisions worth trying are at the nearest multiples, one below and one above.

## Questions that lead there

1. Show `question`. How many operations if you only walk? What would make it shorter?
2. Try a rule: divide when you can, else step down. Show `never-up`, then step through it. What did it miss?
3. How would you find the fewest with no cleverness at all? Show `every-value`, then step through it. Why is the first time we take y the fewest?
4. How many of those boxes were on the best route?
5. When the value is at or below y, can a division help?
6. From 21, would you ever walk past 20 to divide at 15? Show `nearest`, one row at a time.
7. So from a value above y, which ways are left to try?
8. After the division, what question remains? Show `four-ways`, then step through it. What does each way add up?
9. The value 2 comes up twice there. Why may we read its answer the second time?
10. About how many different values can come up, starting from 10,000?

## Traps

- **Dividing whenever it is allowed.** Ask: "You are at 5 and want 4. Is dividing worth it?" Let them run `five-to-four`.
- **Trying only the multiple below.** Ask: "From 9, which multiple of 5 is closer?" Let them run `round-up-then-divide`.
- **Leaving out the straight walk.** Ask: "Must a route divide at all?" Let them run `eleven-to-ten`.
- **Not counting the division itself.** Ask: "How many operations take 22 to 2?" Let them run `example-1`.
- **No stop at or below y.** The value 1 leads to 1 again, and the calls never end. Let them run `example-2`.

## Prerequisites

- Whole-number division and remainders.
- Recursion, and keeping answers in a map.
- Breadth-first search, for the version that tries every value.
