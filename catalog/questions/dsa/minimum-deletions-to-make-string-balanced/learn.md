## Pattern

One pass that carries the best answer for the part read so far. Each new letter updates it from two numbers.

## Key insight

A new b never costs a deletion. A new a either goes, for one more than the fewest so far, or stays, and then every earlier b must go. The fewest deletions so far and the count of b's are enough to pick the cheaper one.

## Questions that lead there

1. Show the question picture. What can a balanced string look like?
2. If you know where the a's end and the b's begin, which letters have to go?
3. Try every place for that split. Show the every-split picture, then step through it. Which row is cheapest?
4. How much work is that for 100,000 letters? What gets counted again and again?
5. When the split moves past one letter, how does the cost change? Show the two-counts picture, then step through it.
6. Now forget the splits. Say the part read so far is balanced at the lowest cost. A b comes next. What does it cost?
7. Now an a comes next. Show the two-choices picture one stage at a time. What are the two things you can do with it?
8. What does each choice cost, and which number do you need to know for it?
9. Show the one-pass picture, then step through it. At each a, ask which choice is cheaper before the step shows it.
10. At position 3, why is one deletion enough for two a's?

## Traps

- **Matching only neighbours.** A b clashes with every a after it, not only the next letter. Let them run `three-b-then-three-a`.
- **Deleting every b that has an a after it.** Deleting one a can be cheaper. Let them run `every-b-trap`.
- **Deleting every a that has a b before it.** Deleting the earlier b's can be cheaper. Let them run `mixed-blocks`.
- **Keeping only a's or only b's.** A split in the middle can beat both. Let them run `two-blocks-each`.

## Prerequisites

- Reading a string one letter at a time.
- Keeping a count and a best value while you go.
