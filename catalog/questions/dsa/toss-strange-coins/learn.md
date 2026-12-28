## Pattern

Dynamic programming over the number of heads: add one coin at a time and keep the chance of each count.

## Key insight

The next coin only changes how many heads there are, so ways with the same count can share one box. To have `j` heads, either we had `j` and this coin lands tails, or we had one fewer and it lands heads.

## Questions that lead there

1. Show `question`. Which coins could the one head be on?
2. What is the chance of heads, then tails, then tails? What do we do with the chances of the different ways?
3. Show `outcomes` with its first coin, then add a coin at a time. What happens to the number of circles in the last row?
4. How many circles would 1,000 coins make?
5. Show the last part of `outcomes`. The two orange circles used different coins. Does the next coin care?
6. So what is the least we need to remember after each coin?
7. Show `table` at its start. What does one box mean? Why is the first one certain?
8. We want `j` heads after this coin. What could we have had before it, and how must the coin land? Now step through `table`. Before each step, ask for the sum.
9. Each row reads only the row above. Could one row do? In which order should we visit the counts?
10. Let them guess, then step through `low-to-high`. How can one coin give two heads?
11. Step through `high-to-low`. Why is every box it reads safe?

## Traps

- **Visiting the counts from low to high.** Ask whether the left box already has this coin in it. Step through the picture that goes up, then let them run `two-fair-coins-one-head`.
- **Forgetting the box for zero heads.** It needs tails from every coin, so each coin must shrink it. Let them run `zero-target`.
- **Working out only one way to land.** One head can be on any coin, and each way adds its chance. Let them run `example-1`.
- **Using the average chance for every coin.** Ask whether an unlikely coin and a likely one act like two middling ones. Let them run `rising-chances`.

## Prerequisites

- Lists and nested loops, including a loop that counts down.
- Multiplying the chances of separate events, and adding the chances of events that can't both happen.
