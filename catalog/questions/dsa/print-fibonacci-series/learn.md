## Pattern

A pair of values that moves along a sequence. The next value comes from the pair, and nothing older is needed. The numbers are handed out one at a time, as a generator does.

## Key insight

We build the list from the front, so the two numbers before a new one are already worked out. Keep them in `a` and `b`. Hand out `a`, then move the pair one place along: `a` becomes the old `b`, and `b` becomes the old `a + b`. Each number then costs one addition.

## Questions that lead there

1. Show `question`. What goes in the third box, and which numbers did you read to get it?
2. A function that follows the rule by calling itself works. What does it ask for to get the 6th number? Show `from-scratch` one stage at a time. Which calls are the same, and why does that get so slow for the 70th number?
3. We build the list from the front. When we want a new number, what have we already worked out?
4. Show the first column of `two-names`. After `a` is handed out, what should `a` and `b` become? Step to the next column and follow the arrows.
5. Step through the rest. Why does `a` never skip a number? When do we stop?
6. What should happen when n is 0? Step through `empty-list` and ask what the last column will return before showing it.

## Traps

- **Putting the first number in before the loop.** It works for every n except 0, where it returns one number instead of none. Show the empty-list picture, then let them run `no-numbers`.
- **Changing a before b is worked out.** Once a is set to the old b, the sum adds the new a, so three numbers come out as 0, 1, 2. Let them run `three-numbers`.
- **Starting the pair at 1 and 1.** The first number is 0. Let them run `one-number`.
- **Stopping one number short.** Ask how many numbers are handed out when n is 3. Let them run `three-numbers`.
- **A 32-bit integer.** The 48th number, 2,971,215,073, doesn't fit. In C++ and Java, let them run `overflow-count`.

## Prerequisites

- Changing two variables at the same moment.
- Building a list by adding to its end.
- A generator: a function that hands out one value each time it is asked, then pauses.
