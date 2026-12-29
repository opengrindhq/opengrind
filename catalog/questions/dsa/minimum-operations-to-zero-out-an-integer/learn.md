## Pattern

Fix the number of moves, then check whether a total can be made from exactly that many powers of two.

## Key insight

With `count` moves, the `num2` part is always `count × num2`. The powers must make the rest. Exactly `count` powers can do that when `count` is at least the number of 1 digits in the rest, and no more than the rest itself.

## Questions that lead there

1. Show `question`. What does a move with i = 0 do to num1 here? Can the number go up?
2. How many sequences of moves are there to try, if you follow them one by one?
3. Say someone tells you there are four moves. Which part of the total do you know already? Show `two-parts` and step through it.
4. So what must the four powers add up to?
5. What is the fewest powers of two that make 17? Show the first step of `cuts`.
6. How could you use one more power and keep the same total? Step through `cuts`.
7. When does the cutting stop? So which numbers of powers work?
8. You don't know the number of moves. Where do you start, and when do you stop? Show `tries` and step through it.
9. What if the total is smaller than the number of moves? Show `too-small`.
10. Can the search go on for ever? How large can the rest get, and how many binary digits is that?

## Traps

- **Forgetting the upper end.** Ask: "Can two powers of two add up to 1?" Let them run `trap`: with 5 and 2, the near miss returns 2.
- **Asking for exactly as many 1 digits as moves.** Ask what one cut does to the number of powers. Let them run `four-moves`, where four powers make 17 and 17 has only two 1 digits.
- **Working in 32 bits.** Ask how far below zero the rest is after nine moves when both numbers are at their highest. In 32 bits it wraps round to a positive number. Let them run `limit-same`, where that returns 9 instead of -1.
- **Stopping as soon as the rest passes num1.** A negative num2 makes the rest grow, and it may take many moves before there are enough. Let them run `negative-one`.

## Prerequisites

- Reading a number in binary, and counting its 1 digits.
- Powers of two: half of one, unless it is 1, is another.
