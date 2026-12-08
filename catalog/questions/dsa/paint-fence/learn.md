## Pattern

Count the ways to build a row one item at a time, where what you may add next depends only on the last few items.

## Key insight

Whether the next post may repeat a colour depends only on whether the last two posts matched. Two running counts, one for each case, are enough to carry the count forward.

## Questions that lead there

1. How many ways are there for two posts? For three?
2. For a third post, what must be true of the first two for it to match the second?
3. Can you split the fences into those whose last two posts match and those whose last two differ?
4. How many colours can a post take if it must differ from the one before it?
5. How do the two counts for one post give the counts for the next?

## Traps

- **Repeating the colour before.** Ask how many colours really differ from the post before. Let them run `three-posts-two-colours`, where the count goes wrong.
- **Forbidding every repeat.** Ask whether two neighbours may share a colour. Let them run `three-posts-two-colours`.
- **One post.** Ask what the answer is when the fence has one post, and what the loop needs for that. Let them run `one-post-one-colour`.

## Prerequisites

- Recurrences and how to write one from a small table.
- Multiplication with small integers.
