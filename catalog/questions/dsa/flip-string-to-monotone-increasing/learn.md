## Pattern

One pass that carries the best answer for the part read so far. Each new character updates it from two numbers.

## Key insight

A new 1 never costs a flip. A new 0 either flips, for one more than the fewest so far, or stays, and then every earlier 1 must flip. The fewest flips so far and the count of 1s are enough to pick the cheaper one.

## Questions that lead there

1. Show the question picture. What can a finished string look like? How many are there for four characters?
2. If you know where the 0s end and the 1s begin, which characters have to flip?
3. Try every place for that edge. Show the every-edge picture, then step through it. Which row is cheapest?
4. How much work is that for 100,000 characters? What gets read again and again?
5. Say the part read so far is in order at the lowest cost. A 1 comes next. What does it cost?
6. Now a 0 comes next. Show the two-choices picture one stage at a time. What are the two things you can do with it?
7. What does each choice cost, and which number do you need to know for it?
8. Show the one-pass picture, then step through it. At each 0, ask which choice is cheaper before the step shows it.
9. At position 3, why is one flip enough for two 0s?

## Traps

- **Only all 0s or all 1s.** An edge in the middle can beat both. Let them run `alternating-short`.
- **Only flipping 0s.** Flipping the earlier 1s can be cheaper. Let them run `one-zero-then-ones`.
- **Missing the edge at the start.** The finished string may hold no 0s at all. Let them run `one-char-one`.
- **Missing the edge at the end.** The finished string may hold no 1s at all. Let them run `one-char-zero`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a count and a best value while you go.
