## Pattern

Merge sort on a linked list. Cut the list in the middle, sort each half the same way, then merge the two sorted halves. This is divide and conquer.

## Key insight

Joining two sorted lists takes one walk, because the smallest value left is always at one of the two fronts. Halving gives those sorted lists: a list of one node is already sorted. There are only about log n levels of halving, and each costs one walk.

## Questions that lead there

1. Show `question`. What can you do cheaply in a linked list, and what can't you do?
2. What is the plainest way to sort these nodes? Show `insert`, then step through it.
3. Look at the orange boxes. What do they count, and which input makes them worst?
4. That walk placed one node. What if you had two lists that were each already sorted: how much walking would joining them take?
5. Where could two sorted lists come from? When is a list sorted without doing anything?
6. How do you find the middle when you can only walk? Show `middle`, then step through it.
7. Why does fast start one node ahead? Try it on a list of two nodes.
8. What must happen to the link after slow, and what goes wrong without that?
9. Show `pieces`. Which boxes are sorted before any merge? Step through the merges.
10. In one merge, which nodes could be the smallest left? Show `merge`, then step through it.
11. What do you do when one half runs out? What if the two fronts are equal?
12. Count the levels in `pieces`. How much work is one level, and how many levels would 50,000 nodes take?

## Traps

- **A single bubble pass.** Ask: "Where does the smallest value end up after one pass?" Let them run `reversed-run`.
- **Merging equal values into one node.** Ask: "Do both belong in the answer?" Let them run `duplicates-mixed`.
- **Starting slow and fast on the same node.** Ask which node slow ends on with two nodes, and how long the first half is then. Let them run `two-nodes`.
- **Not cutting the link after slow.** Ask where the first half ends if that link stays.
- **An empty list.** Ask what the first line of the function reads. Let them run `empty-list`.

## Prerequisites

- Linked lists: following `next` and changing links without losing the rest of the list.
- Recursion: a function that calls itself on a smaller input.
- A spare node before the first one, often called a dummy head.
