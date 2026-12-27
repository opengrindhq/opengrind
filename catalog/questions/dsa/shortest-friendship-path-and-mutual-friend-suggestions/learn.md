## Pattern

Breadth-first search from the target to get hop counts, then a greedy walk from the source. A tally over the friends' lists gives the suggestions.

## Key insight

Once every user knows how many hops it is from the target, each friend one hop closer keeps the chain shortest. So we can always take the smallest of them.

## Questions that lead there

1. Show `question`. How many shortest chains can you find from user 0 to user 6? Which one must we return?
2. What if we listed every shortest chain and compared them? How many could there be after twenty choices in a row?
3. You stand on user 0. What would you need to know about its friends to pick the next user safely?
4. Where should a search start, to tell every user how far the target is? Show `hops`, then step through it.
5. Why is a count final the first time it is written?
6. Two friends are both one hop closer. Does the choice change the length? Which one do you take? Show `walk`, then step through it.
7. What if we search from the source and remember who reached each user first? Show `first-parent`, then step through it.
8. Now the suggestions. Whose lists name everyone who shares a friend with the source? Show `suggestions`, then step through it.
9. Which names do we skip, and what does it mean when a name comes up twice?

## Traps

- **Keeping the first way in.** A search from the source with parents returns whichever short chain the list order favours. Let them run `parent-path-trap`, where it goes through 2 and not 1.
- **Walking forward on counts from the source.** Ask: "Does a friend farther from the source always lead to the target?" Let them run `hub-suggestions`, where the walk gets stuck at user 5.
- **Suggesting someone who is already a friend.** Friends of the source can be friends with each other. Let them run `triangle`.
- **Suggesting the source itself.** Every friend's list names the source. Let them run `two-users-friends`.
- **Forgetting the count or the tie rule.** Listing each suggestion once, in number order, fails on `example-4`. Sorting by the count alone fails on `tied-suggestions`.

## Prerequisites

- A graph as lists of neighbours.
- Breadth-first search with a queue.
- Counting with a hash map, and sorting by two keys.
