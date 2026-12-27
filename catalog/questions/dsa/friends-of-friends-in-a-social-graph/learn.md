## Pattern

Shortest distances in a graph where every line counts as one step: breadth-first search from the source, then keep one distance.

## Key insight

Hand out the counts nearest first. Then the first count a user gets is the fewest friendships to them, so a direct friend already has a 1 before anyone could give it a 2.

## Questions that lead there

1. Show `question`. Which users are direct friends of the source? Which users can you reach through them?
2. User 2 is a friend of user 1. Does that put user 2 in the answer?
3. How would you find one user's friends from the two lists? What does that cost if you do it for every direct friend?
4. What could you build in one pass, so that a user's friends are at hand?
5. What single number for each user would tell you whether they belong in the answer?
6. Who should get their number first, so that no number has to be corrected later? What keeps users waiting in that order?
7. Show `rings`, then step through it. Stop where user 1 looks at user 2. Why does user 2 keep its count?
8. User 4 was met before user 3. How do you return them in increasing order without sorting? Show `collect`, then step through it.
9. What if you took every friend of a friend and removed only the source? Show `friends-kept`, then step through it.
10. When could the walk stop early? Does that change the cost in O terms?

## Traps

- **Keeping direct friends.** They collect every friend of a friend and remove only the source. Show the picture of the near miss, then let them run `triangle-no-two-hop`: it returns 1 and 2, and the answer is empty.
- **Adding each friendship one way only.** Ask: "Who are user 2's friends if you store only left to right?" On `example-2` the walk never goes down to user 1, so user 0 is missing from the answer.
- **Returning users in the order they were met.** Let them run `unsorted-edges`: the walk meets user 2 before user 0, but the answer lists 0 first.
- **Taking the newest user instead of the oldest.** With a stack in place of the queue, the walk goes deep first. On `five-cycle`, user 2 is reached the long way round with a count of 3, and goes missing from the answer.

## Prerequisites

- Lists of neighbours for a graph.
- A queue: first in, first out.
