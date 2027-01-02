## Pattern

Work out the answer for every possible pair once, with running totals, then look it up for each position.

## Key insight

One walk from a letter passes every other letter. Its running total at each one is the price of getting there, so nothing has to be walked twice.

## Questions that lead there

1. Show `question`. Does changing one letter affect the price of another?
2. Take `z` to `f`. Which two routes are there, and how many shifts does each take?
3. Which letter sets the price of a shift, the one it leaves or the one it reaches?
4. Could turning back, or going round a second time, ever help? What do we know about the costs?
5. Is the route with fewer shifts always the cheaper one? Show `both-walks`, then step through it.
6. How many additions does each position need? What about 100,000 positions?
7. Show `one-walk`, and step to the end of the first walk. What is the total at `b`?
8. Now step through the second walk. What did it find out that we didn't know?
9. If the walk from `z` went on through 25 shifts, which prices would we have?
10. How many starting letters are there? So how much work is it to price them all, both ways?
11. What is left to do at each position? Show `row-of-z`, then step through it.

## Traps

- **Going the way with fewer shifts.** Ask what happens when the one short shift is very dear. Let them run `trap-long-way-cheaper`.
- **Paying for the letter a shift lands on.** Ask which letter's cost z to a uses. Let them run `round-from-z`, which gives 23 instead of 28.
- **Losing the wrap-around.** In C++, Java and JavaScript, `(b - a) % 26` is negative when b is the smaller index. Add 26 before taking the remainder. `round-from-z` catches it.
- **Totals in 32 bits.** One position can cost 13 billion. Let them run `big-far-apart` in C++ or Java.

## Prerequisites

- Turning a letter into an index from 0 to 25.
- Remainders, to wrap round the end of the alphabet.
- Keeping a running total.
