## Pattern

Put one side's values in a hash set, then ask it for the partner each value on the other side needs.

## Key insight

Once you pick a value, its partner is fixed: the target minus that value. If the first tree's values are in a set, one question settles a value of the second tree against the whole first tree.

## Questions that lead there

1. Show `question`. Which value from each tree makes the target?
2. Pick one value from the first tree. What must the other value be?
3. The second tree is a search tree. How would you look for that value from its root?
4. Show `search-each`, then step through it. Why does one failed search cross out a whole row?
5. In that picture, 8 needs 12, and the first tree has a 12. Why doesn't that count?
6. Which node do all the searches compare? How long could a search be if the second tree were one long chain?
7. Each search asks whether a tree holds a value. What could you build once to answer that at once?
8. Show `ask-the-set`, then step through it. Which tree fills the set, and which tree asks?
9. Why does one question cross out a whole column?
10. How do you know no pair was missed when the walk ends? Show `no-pair`, then step through it.
11. What does the set cost, and what did it save?

## Traps

- **Pairing two values from the same tree.** Ask: "Which tree does each value come from?" Let them run `same-tree-trap`.
- **Skipping a partner that equals the value.** Ask: "Could each tree hold its own copy?" Let them run `half-target-trap`.
- **Stopping at the first missing partner.** Ask: "Does one miss settle the other values?" Let them run `example-1`.

## Prerequisites

- Binary search trees: smaller values on a node's left, larger ones on its right.
- Visiting every node of a tree, with calls or with a list of nodes still to visit.
- Hash sets: adding a value and asking whether a value is there.
