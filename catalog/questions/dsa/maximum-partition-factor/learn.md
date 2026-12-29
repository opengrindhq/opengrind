## Pattern

Binary search on the answer, where each guess is checked by two-colouring the points that are too close.

## Key insight

For a guessed distance, two points that are closer must go into different groups, so one point's group forces all the points linked to it. A larger guess only adds links, so guesses work up to some distance and fail from there on.

## Questions that lead there

1. Show `question`. If B and C share a group and A goes alone, what does that split score?
2. How would you find the best split with no cleverness at all? Show `every-split`, then step through it.
3. What happens to the number of splits with each extra point? How about 300 points?
4. Suppose I only ask: can a split score at least 8000? Show `forced` with just the points. Which pairs can't share a group?
5. Show the lines. Put A in the blue group. Who has no choice now? Step on.
6. Every point has a colour. How do you know the guess works? C and D share a group: is that allowed?
7. Now make the guess a little larger. What changes, and what stays? Step to the last stage.
8. If a guess fails, can a larger one work? If one works, what about a smaller one?
9. So which guess would you try first, and which next? Show `halving`, then step through it.
10. Guess 7 works and guess 8 fails. Why is the answer 7?
11. What should the check do when some points have no path of links to the first one?
12. What is the answer for two points, and what would the search say?

## Traps

- **Linking pairs exactly at the guess.** Ask: "B and C are 7 apart. Can they share a group when the guess is 7?" With `<=` the search returns 6. Let them run `example-1`.
- **Forgetting two points.** Ask: "What does each group hold?" The search climbs to 40000, but the answer is 0. Let them run `two-points`.
- **Starting the check from the first point only.** Ask: "What if the clash is among points far from the first one?" Let them run `far-from-first`.
- **Only looking for three points that are all too close.** Ask: "Can a ring of five links be split?" Let them run `example-4`.
- **Skipping points that already have a colour.** Ask: "Which link shows that a guess fails?" Without comparing the two colours, every guess works. Let them run `example-2`.
- **Starting hi too low.** Ask: "How far apart can two points be when both x and y differ?" Let them run `corners-max`.

## Prerequisites

- Binary search on a range of numbers.
- Walking a graph with a stack or a queue.
