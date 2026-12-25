## Pattern

Count the ways to build a row one item at a time, when what you may add next depends only on the last few items. This is dynamic programming along a line.

## Key insight

The next post may repeat a colour only if the last two posts differ. It may always take one of the other colours. So two counts are enough: the fences whose last two posts match, and the fences whose last two posts differ.

## Questions that lead there

1. Show `question`. Why is the first fence allowed, and the second not?
2. How many ways are there to paint two posts with three colours? Can any of them break the rule?
3. Show `third-post` with only the pairs. What do the blue rows have in common? What about the orange ones?
4. Add a third post to a blue row. Which colours are allowed? Now show `third-post` up to "after a match".
5. Add a third post to an orange row. What is different this time? Show the last part.
6. Of the fences with three posts, how many end in a match? How many end in a difference? Which older counts did you use?
7. Did you need to know the actual colours, or how many fences there were in each group?
8. Show `grow`, then step through it. At each arrow, why does the count come from that box and not another?
9. Which older counts does the next post still need? In which order must the code update them?

## Traps

- **Multiplying by every colour.** Ask how many colours really differ from the post before. Let them run `three-posts-two-colours`.
- **Forbidding every repeat.** Ask whether two neighbours may share a colour. Let them run `three-posts-two-colours`.
- **Letting a match follow a match.** Ask what the last three posts look like then. Let them run `three-posts-one-colour`, where the answer is 0.
- **Updating in the wrong order.** If the match count changes first and is then used in the sum, the sum is wrong. Let them run `example-1`.
- **One post.** Ask what the last two posts are when there is only one. Let them run `example-2`.

## Prerequisites

- A loop that carries a few values from one pass to the next.
- Counting choices by multiplying: 3 colours, then 2, make 6 ways.
