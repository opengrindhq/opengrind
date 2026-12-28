## Pattern

Follow the one number that decides, and check what a step does to it. If no step changes it, the starting input holds the answer and nothing has to be simulated.

## Key insight

A removed node is a rebel, so its parent loses a rebellious child. It had no loyal child, so its parent gains only rebellious ones. No node left in the tree gains or loses a loyal child, so the rebels that go are known from the start.

## Questions that lead there

1. Show `question`. Which rebels can go right now? Why can't node 4?
2. Node 2 and node 3 can both go. Which one goes first?
3. How would you do this with no cleverness at all? Show `rounds`, then step through it.
4. Node 3 goes. Who gets its children?
5. How many rounds does a line of 100,000 rebels need, and how much does each round read?
6. What is the only thing about its children that keeps a rebel in the tree?
7. Node 3 goes. What kind of child does node 4 lose? What kind can it gain?
8. Show `same-counts`, then step through it. What do you notice about the rows?
9. So when do you know who will go? And in what order do they go?
10. How would you find every node with a loyal child in one pass? Show `mark-parents`, then step through it.
11. What is left to do? Show `take-rebels`, then step through it.

## Traps

- **Removing only nodes with no children.** Ask: "Node 3 has two children, both rebels. What holds it back?" Let them run `rebel-parents-trap`.
- **Looking at grandchildren.** Ask which nodes the rule talks about. Let them run `example-2`.
- **Listing nodes in the order of a walk.** Ask whether a parent always has the smaller number. Let them run `example-4`.
- **Starting the marking pass at node 0.** Ask what the root's parent is, and what that position means in their language. In Python, let them run `example-1`.
- **Simulating every removal.** Right, but too slow. Let them run `large-chain`.

## Prerequisites

- Trees given as a list of parents.
- A single pass over a list, and a list of true or false marks by position.
