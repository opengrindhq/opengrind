## Pattern

Walk the two sides of a tree together, two facing nodes at a time, and pass the level number down.

## Key insight

Reversing a level makes each value trade places with the one facing it across the middle. Two facing nodes lead to two more facing pairs on the level below: the outer children and the inner children. So one recursion reaches every pair, and it swaps values only on odd levels.

## Questions that lead there

1. Show `question`. Which levels changed, and what happened to the values on them?
2. What is the most direct way to reverse one level? Show `by-level`, then step through it.
3. Only the values moved. Why does that matter for the next level?
4. Why did we still walk level 2, when nothing on it changes?
5. How many nodes does the list hold on the last level?
6. When a level is reversed, where does its first value go? Its second? So which two nodes trade?
7. On level 1 the two children of the root trade. On the level below, which nodes face each other?
8. So given two facing nodes, how do you find the facing pairs below them?
9. Now show `facing-pairs`, then step through it. What does each swap settle on the bottom level?
10. How many calls are open at once?

## Traps

- **Swapping whole subtrees.** Ask what that does to level 2. Let them run `seven-ascending`.
- **Stopping after level 1, or at the first even level.** Ask how many odd levels a four-level tree has. Let them run `fifteen-deep`.
- **Counting the root as level 1.** Ask which level the root is on. Let them run `three-nodes`.
- **Matching a left child with a left child.** Ask which node is as far from the middle on the other side. Let them run `fifteen-deep`.

## Prerequisites

- Binary trees: nodes, left and right children, and levels counted from the root.
- Recursion: a function that calls itself on a smaller input and stops at a missing node.
