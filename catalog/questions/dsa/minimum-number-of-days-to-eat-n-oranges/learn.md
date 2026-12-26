## Pattern

Fewest steps to shrink a number. Solve each smaller pile once, and find out which piles are worth solving at all.

## Key insight

Two oranges eaten before halving do the work of one eaten after it. Three eaten before a two-thirds bite do the same. So eat only the remainder before a bite. Then every pile reached is n divided by 2s and 3s, rounded down, and there are only a few hundred.

## Questions that lead there

1. Show `question`. What can you do with this pile today? What can you do tomorrow?
2. Is the biggest bite always the best move? Show `biggest-bite`, then step through it. Where should it have done something else?
3. If no move is always best, what would you need to know about the piles each move leaves?
4. Show `every-pile` and step through it. Which boxes does each new box read? Why are they always final by then?
5. How many boxes is that for 2 billion oranges?
6. From 10, compare eating two and then halving with halving and then eating one. Show `bite-sooner`. What does that say about how many oranges to eat before a bite?
7. So which two plans are left for a pile, and what does each one cost?
8. Show `few-piles` and step through it. At each step, what is eaten first, what does the bite leave, and what is the sum? Why is there nothing under the orange piles?
9. Which boxes stayed empty? How many piles can come up for 2 billion?
10. Why does an empty pile need its own answer?

## Traps

- **Always taking the biggest bite.** Ask: "At 10, what could you do instead of halving?" Let them run `twenty-oranges`.
- **Leaving out the two-thirds bite.** Ask: "What can a pile of 9 become in one day?" Let them run `nine-oranges`.
- **No answer of its own for an empty pile.** A pile of 0 then asks about a pile of 0, and the calls never stop. Let them run `two-oranges`.
- **Using the wrong remainder.** Taking the remainder by 2 for both plans gives the thirds plan the wrong cost. Let them run `five-oranges`.
- **Trying one orange fewer from every pile.** The recursion then visits every pile below n. Let them run `at-limit`.

## Prerequisites

- Recursion, and remembering answers in a memo.
- Whole-number division and remainders.
