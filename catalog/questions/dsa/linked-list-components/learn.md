## Pattern

One walk along the list with a fast membership check, counting each group where it starts.

## Key insight

Every group has exactly one first node, so counting first nodes counts groups. A wanted node is first when the node before it was not wanted, and a flag carried along the walk remembers that.

## Questions that lead there

1. Show `question`. Which nodes belong together, and how many groups are there?
2. Can `nums` alone tell you which values are neighbours? What can?
3. At a node, how would you find out whether its value is in `nums`? Show `search`, then step through it.
4. Which nodes cost the most comparisons there? What would make each check quick?
5. A group can hold many nodes, but we add one for it. Which of its nodes would you count, and why that one?
6. You are at a wanted node. What do you need to know about the node before it?
7. You can't step back in this list. What can you carry with you instead?
8. What should it be before the head, and after an unwanted node? Show `count-starts`, then step through it.
9. What if we forget to change it at an unwanted node? Show `never-cleared`, then step through it.

## Traps

- **Joining values that are close in number.** Ask: "Are 0 and 1 next to each other in the list?" Let them run `value-neighbours`.
- **Never clearing the flag.** Ask what the flag should say after an unwanted node. Let them run `two-runs`.
- **Counting only when a group ends.** A group that reaches the last node has no unwanted node after it. Let them run `single-node`.
- **Counting every wanted node.** Ask how many groups a whole wanted list makes. Let them run `pair-joined`.

## Prerequisites

- Walking a linked list from the head to the end.
- Hash sets, for a quick membership check.
- Carrying a true or false value from one step of a loop to the next.
