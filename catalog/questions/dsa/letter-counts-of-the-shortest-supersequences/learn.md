## Pattern

Dynamic programming over subsets (a bitmask), where each subset is checked for a loop by a topological sort that removes one letter.

## Key insight

A letter used twice can sit at both ends of the string, so it never gets in the way. Only the letters used once need an order, so the answer is every largest set of letters with no loop of words and no word like `aa`.

## Questions that lead there

1. Show `question`. Why can't all three letters appear once here?
2. For the word `ab`, which copy of `a` is the best one to use? Which copy of `b`?
3. So what is the most copies a letter could ever need? Where would you put them? Show `two-copies`, one group at a time.
4. Which words still depend on the order in the middle?
5. Draw the words as arrows. When can the letters used once not be put in order?
6. Does every letter on a loop need two copies? Show `double-them-all`, then step through it.
7. Which sets of letters would you try first, and when can you stop? Show `fewest-first`, then step through it.
8. Testing `b, c, d` took out `d`. Which question was left, and had we answered it before?
9. In what order should the sets be judged so that the rest is always known? Show `reuse-the-rest`, then step through it.
10. Once every set is judged, how do you turn a set into an array of counts?

## Traps

- **Doubling every letter on a loop.** Ask how many letters must be doubled to break one loop. Let them run `four-letter-loop`.
- **Stopping at the first set that works.** Ask whether another set of the same size could work too. Let them run `two-letter-loop`.
- **Forgetting the word with one letter twice.** It draws no arrow to another letter, so it is easy to skip. Ask how many copies of a the word aa needs. Let them run `double-letter`.
- **Counting arrows from letters used twice.** Ask where the front copy of a doubled letter stands. Let them run `example-4`.

## Prerequisites

- Arrows between items (a directed graph), and what a loop in it means.
- Ordering items one at a time by taking one that nothing must come before.
- Bit operations: a set of letters as the bits of one number.
