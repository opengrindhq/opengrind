## Pattern

Lowest common ancestor: write down every node's parent, climb from both nodes to where they meet, then read the path between them.

## Key insight

The path climbs to the lowest node above both ends, then goes down. Put its edge labels in one row, and every turn is two neighbours that differ, the pair at the top included.

## Questions that lead there

1. Show `question`. What makes the green node a turn, and why is node 2 not one?
2. If you had the labels of the path in a row, how would you count the turns?
3. From a node, which edges can the code follow, and which one can't it? Show `search-again`, then step through it.
4. You have the labels of both climbs, up to the root. Which of them are not on the path? Show `drop-shared`, then step through it.
5. Look at `search-again` once more. Which nodes were read more than once? What could you write down to read them only once?
6. Show `parents`, then step through it. Why do we keep the label as well as the parent?
7. Mark every node above the source. Now climb from the destination. Where should you stop, and why there? Show `two-climbs`, then step through it.
8. In which order does the path use the labels you noted from the destination?
9. Show `compare-pairs`, then step through it. Why do the two labels at the top always differ?
10. What would go wrong if you counted each side alone? Show `halves`.

## Traps

- **Counting each side alone.** Ask: "Where does the path change from going up to going down? Who compares the two edges there?" Let them run `siblings-trap`.
- **Joining the destination's labels as they were noted.** Ask: "Which label did you note first, and when does the path reach it?" Let them run `example-2`.
- **Labelling an edge by the way you walk it.** Ask: "Does the edge change when you walk it upward?" Let them run `example-1`.
- **Always climbing to the root.** The path would go up past the meeting node and come back, and count turns there. Let them run `example-4`.
- **Leaving the source out of the marked nodes.** Ask what happens when the destination is below the source. Let them run `root-to-leaf`.

## Prerequisites

- Visiting every node of a binary tree with a loop.
- Maps and sets.
