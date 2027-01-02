## Pattern

Counting in blocks. To find position `k` in a sorted list too long to make, count how many items each choice leads, and skip whole blocks.

## Key insight

Routes with H next come before routes with V next. So count the routes with H next. If the position we want is within that block, take H. If it is past the block, take V and subtract the size of the block.

## Questions that lead there

1. Show `question`. Which route is at position 2, and how did you find it?
2. How would you find position `k` with no cleverness at all? How many routes does the farthest cell have?
3. In dictionary order, where are the routes that start with H? Where are those that start with V?
4. So what one number would settle the first letter?
5. Go 2 right and 2 down. Say the first letter is H. What is left to place, and where? Show `h-starts` up to the three places.
6. How many ways are there? Step on to the three rows, then to the sum.
7. Say `h` right and `v` down steps are left. How many routes have H next?
8. Show `skip-blocks` at its start. We want position 6. Is it in the block of routes that start with H?
9. Take the first step. Three routes are gone. Which position do we want among those left?
10. Step to the end, comparing the two numbers before each step.
11. What if the position is inside the block? Show `keep-block`, then step through it. What is dropped, and why doesn't the position change?
12. In its last step, why is the block empty?
13. What if we count every open route, and never lower the position? Show `count-too-much`, then step through it.

## Traps

- **Counting every open route.** The block is C(h - 1 + v, v), not C(h + v, v). Ask how many of the two routes start with H. Let them run `second-of-two`: it gives HV, not VH.
- **Keeping the old position after a skip.** Ask: "One route is gone. Is ours still second?" Let them run `example-1`: it gives VVV, not VHV.
- **Using `<` where `<=` is needed.** Ask whether position 1 is inside a block of one. Let them run `first-of-two`: it gives VH, not HV.
- **Choosing the places for H when no right step is left.** The block can also be written C(h - 1 + v, h - 1). With h at 0, that asks for -1 places, and Python stops with an error on `example-1`. No route has H next there, so the block is 0. Ask what the last step of `example-1` counts.
- **Putting V before H.** Ask which letter comes first in the alphabet. Let them run `example-2`: it gives HHHV, not VHHH.

## Prerequisites

- Dictionary order of strings.
- A loop that keeps a few counts.
- Choosing places out of a row helps, but the lesson builds it.
