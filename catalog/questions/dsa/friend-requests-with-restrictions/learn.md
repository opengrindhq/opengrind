## Pattern

Union-find: keep track of groups that only ever join, and check each join before making it.

## Key insight

Joining two groups links a forbidden pair exactly when that pair has one person in each group. So compare every forbidden pair with the two groups before joining them.

## Questions that lead there

1. Show `question`. Which of the three requests can be accepted, and which one can't?
2. What if we refuse only when the two people asking are a forbidden pair? Show `chain`, then step through it. Which request went wrong, and why?
3. After some requests are accepted, what do you need to know about a person: their friends, or everyone they are linked to?
4. How could one number per person tell you whether two people are linked?
5. A request would join two groups. Which people become linked who were not linked before?
6. So where must the two people of a forbidden pair be for the join to break the rule?
7. Show `groups`, then step through it. Before each step, look at the coloured pairs and say whether the request will be accepted.
8. In the fifth request, both people are in one group. Why is there nothing to check?
9. When a join is accepted, whose labels change?

## Traps

- **Checking only the two people who ask.** Ask who else becomes linked when they do. Let them run `chain-trap`.
- **Refusing two people who are already linked.** Ask what the request links that wasn't linked before. Let them run `repeat-requests`.
- **Testing a forbidden pair one way round.** Ask which of its two people is in the first group. Let them run `reversed-restriction`.
- **Changing a label while still comparing with it.** Ask what the loop compares with once it has relabelled the second person. Let them run `example-1`.
- **Joining the groups after a refusal.** Ask what a refused request should change. Let them run `example-3`.

## Prerequisites

- Arrays indexed by a person's number.
- Nested loops, and what they cost.
