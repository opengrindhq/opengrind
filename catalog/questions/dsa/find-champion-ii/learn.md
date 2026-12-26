## Pattern

Marking every node that some edge points at, then reading the answer from the nodes with no mark. In graph words, it looks for the nodes whose in-degree is 0.

## Key insight

An edge settles one team for good: its weaker team is beaten. One pass that marks every weaker team leaves exactly the unbeaten teams with no mark. The answer is the one team left, or -1 when there are more.

## Questions that lead there

1. Show `question`. Which teams does nobody beat? What should we return here?
2. Take just one team. How could you use the edges to tell whether it is beaten? Show `scan`, then step through it.
3. How many times did we go back to the first edge? What did we learn from it each time?
4. Read one edge, from 3 to 2. Which of the two teams do you now know something final about?
5. So what is the least you need to keep after reading an edge? Show `mark`, then step through it.
6. Some edges changed nothing. Why is that fine?
7. The marks are done. How do you get the answer from them? Show `count`, then step through it.
8. Could you return as soon as you meet an unbeaten team? Show `two-left`, then step through it.
9. What would be left if you marked the first number of each edge? Show `flipped`, then step through it.
10. Can every team be beaten? Start at any team and keep stepping to one that beats it. Where must you stop?

## Traps

- **Returning the first unbeaten team.** Ask: "What if a later team is also unbeaten?" Let them run `two-tops`.
- **Marking the stronger team.** Ask: "In the edge from 3 to 2, which team is the stronger one?" Let them run `chain-four`.
- **Looking only at teams named in an edge.** A team in no edge is unbeaten too. Let them run `isolated-unbeaten`.
- **Returning -1 whenever there are no edges.** One team alone is the champion. Let them run `single-team`.

## Prerequisites

- Reading a list of pairs as edges from one team to another.
- Keeping one true or false for each team, in a list indexed by team number.
