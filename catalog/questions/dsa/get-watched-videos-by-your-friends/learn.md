## Pattern

Shortest distances in a graph where every line counts as one step: breadth-first search from you, then a count over the people at one distance.

## Key insight

Give out distances nearest first. Then the first distance a person gets is their shortest, so a closer person already has a smaller one and is never mistaken for someone at `level`.

## Questions that lead there

1. Show `question`. Which people are your friends? Who is exactly two friendships away?
2. Person 2 is a friend of person 1. Does that put person 2 two away from you?
3. What single number for each person would tell you whether their videos count?
4. Who should get their number first, so that no number has to be corrected later? What keeps people waiting in that order?
5. Show `spread`, then step through it. Stop when person 1 is taken. Why does person 2 keep a distance of 1?
6. Person 3 is at the level asked for. Why don't we look at their friends?
7. Now you know whose videos count. Person 3 lists Cats twice. How much should that add to its count?
8. Two videos have the same count. Which goes first? Show `tally`, then step through it.
9. What if you took two steps to every friend and never recorded who was reached? Show `walk-back`, then step through it.
10. What does the walk cost? What does the sort add?

## Traps

- **Walking back.** They take steps to every friend and never record who was reached. Show the picture of the near miss, then let them run `triangle-level-two`: all three people are counted, and the answer is empty.
- **Going deep first.** They follow one chain to its end and keep the first distance found. On `triangle-level-two`, person 2 is reached through person 1 and gets a 2, so C is returned. Ask which chain to person 2 is the shortest.
- **Counting everyone up to the level.** Ask what the word "exactly" rules out. On `example-2` the friends' videos X, Y and Z join the answer.
- **Counting listings, not people.** Let them run `repeat-in-one-list`: K is listed three times by one person, gets 3, and lands after L.
- **Sorting by name alone.** Let them run `tie-alphabetical`: zebra has the lowest count, so it goes first.

## Prerequisites

- Lists of friends as a graph.
- A queue: first in, first out.
- Counting with a hash map, and sorting by two keys.
