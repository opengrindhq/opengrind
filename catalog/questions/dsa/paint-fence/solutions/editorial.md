# Paint Fence

## Track two counts per post

Split the fences that end at the current post into two groups. In the first group, the last two posts have the same colour. In the second, they differ.

A post can match its neighbour only when the two posts before it differed. So the first group after a post is exactly the second group before it. A post can differ from its neighbour in any of the k minus 1 other colours, so the second group after a post is the total of both groups before it, times k minus 1.

Take n equal to 4 and k equal to 3. After two posts, the first group holds 3 fences and the second holds 6, a total of 9. After the third post, the first group is 6 and the second is (3 + 6) times 2, which is 18. After the fourth post, the first group is 18 and the second is (6 + 18) times 2, which is 48. The total is 18 + 48 = 66.

The loop runs once for each post after the second, so the time is O(n). Only the two counts are kept, so the space is O(1). A single post is a special case, since no pair exists yet.
