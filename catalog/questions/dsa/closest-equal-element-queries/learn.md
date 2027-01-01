## Pattern

Group indices by value in a hash map, then compare each index only with its neighbours in the group, wrapping around the circle.

## Key insight

Walking either way around the circle, the first copy you meet is the next or the previous one in the group. Every other copy lies past one of those two, so two distances settle each index.

## Questions that lead there

1. Show `question`. Index 5 holds 6. Which other indices hold 6, and how far is each one?
2. There are two ways around a circle. If one way is 5 steps out of 6, how long is the other?
3. How would you answer one query with no cleverness? Show `read-every-index`, then step through it.
4. How many reads is that for 100,000 indices and 100,000 queries? Which of them were wasted?
5. What could you note down in one pass, so that no query has to search for its partners? Show `same-value`, then step through it.
6. Why is each row already in increasing order?
7. Say a number has a thousand copies. Standing on one of them and walking forward, which copy do you meet first? And walking back?
8. Can any other copy be closer than both of those? Show `two-neighbours`, then step through it and watch what gets crossed out.
9. What comes after the last index of a row? What comes before the first?
10. What should happen to a number that appears only once?

## Traps

- **Forgetting the circle.** The plain difference of two indices misses the way across the end. Let them run `wrap-pair`, where it gives 2 and the answer is 1.
- **Leaving the ends of a group without a wrap.** The first index of a group has a previous copy too: the last one. Let them run `wrap-to-far-end`, where the two ends of the array are neighbours.
- **Looking one way only.** Measuring just the next copy fails when the previous one is closer. Let them run `value-at-end`.
- **A number that appears once.** With the wrap, its next copy is itself, at distance 0. Let them run `all-distinct`, where every answer is -1.

## Prerequisites

- Hash maps that hold a list for each key.
- The remainder operator, and what it does with a negative number in your language.
