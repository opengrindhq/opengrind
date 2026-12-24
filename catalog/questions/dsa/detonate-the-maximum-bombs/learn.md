## Pattern

Reachability in a directed graph, from every start. Bombs are nodes, and an arrow runs from a bomb to each bomb whose centre is in its circle. Search from each bomb and keep the largest count.

## Key insight

Whether bomb `i` sets off bomb `j` depends only on the two centres and the radius of `i`. So the arrows are fixed, and they may go one way. The bombs a start sets off are exactly those its arrows lead to.

## Questions that lead there

1. Show `question`. Bomb 1 goes off. Which bombs go off right after it?
2. Is that all? What does each of those do next?
3. How do you test whether one bomb's centre is in another's circle, without a square root?
4. Bomb 1 sets off bomb 0. Must bomb 0 set off bomb 1? Show `links`, and step through one way and the other way.
5. Show the last step of `links`. Do these arrows change when you pick another start?
6. Starting from bomb 1, how would you find every bomb that goes off and count each one once?
7. Show `search`, and step through the first two starts. What does the line of waiting bombs hold?
8. Bomb 2's circle holds a bomb that has gone off already. What should happen, and why?
9. What must be cleared before the next start?
10. Why not join bombs into groups and take the largest? Show `two-way`, then step through it.
11. How many circles does one start check, and how many starts are there?

## Traps

- **Treating a blast as two-way.** Ask: "Does the small bomb in the middle reach either big one?" Let them run `undirected-trap`.
- **Keeping the marks from an earlier start.** Ask what the second start does with a bomb the first one set off. Let them run `small-listed-first`.
- **Leaving out the edge.** Ask whether a bomb at a distance of exactly the radius goes off. Let them run `edge-reach`.
- **Overflow in C++ or Java.** Ask how large the squared distance can get when coordinates go up to 100,000. Let them run `far-apart-overflow`.

## Prerequisites

- The squared distance between two points.
- Graphs as nodes and arrows, and a search from one node with a queue or a stack.
- A list of true and false values to mark what has been seen.
