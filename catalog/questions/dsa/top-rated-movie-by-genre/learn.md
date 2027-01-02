## Pattern

One pass over the list that keeps a leader, the winner among the movies read so far.

## Key insight

A movie that loses once can never be the answer, because the movie that beat it is still in the list. So the leader is the only movie to remember. A higher rating takes the lead, and on equal ratings the title that comes first in dictionary order does.

## Questions that lead there

1. Show `question`. Which movies have the highest rating? Which title do we return, and why?
2. You could check each movie against every other one. With 100,000 movies, about how many comparisons is that?
3. Night Train is rated lower than Harbor Lights. After you know that, can Night Train still be the answer? Why not?
4. So as you read the list, which movies do you need to remember?
5. Which movie can be the leader before you compare anything?
6. Show `one-pass` at its start, then step through it. Before each step, ask: is this bar longer than the blue one, equal to it or shorter?
7. At the last step, Quiet Road's bar is as long as the leader's. Who leads now, and what decided it?
8. Show `equal-ratings`. Alpha Team comes later in the list than Zed Files. Does that matter?
9. Show `which-first`, one pair at a time. Before each pair, ask which title comes first.
10. Show `only-higher`. This version changes the leader only for a higher rating. What does it return, and what is the right answer?

## Traps

- **Keeping the first of two tied movies.** Ask: "What happens when a later movie has the same rating and its title comes first?" Let them run `first-max-trap`.
- **Letting the title that comes last win a tie.** Taking the largest pair of rating and title does this. Ask: "On equal ratings, do you want the title that comes first or last?" Let them run `example-1`.
- **Comparing titles when the ratings differ.** Ask: "Can a movie with a lower rating win because of its title?" Let them run `falling`.
- **Starting from an empty title and rating 0.** Ask: "What if the only movie is rated 0?" Let them run `lone-zero`.
- **Changing the titles to lowercase first.** Ask: "Which comes first, a capital B or a small a?" Let them run `capital-first`.

## Prerequisites

- Looping over a list and keeping one value from it.
- Reading two lists at the same position.
- Comparing two strings in dictionary order.
