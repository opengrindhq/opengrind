## Pattern

One depth-first walk that carries a small number up the tree. Each server reports how far back up its subtree can reach, and a link is critical when nothing below it can reach past its upper end.

## Key insight

Number the servers in the order the walk first reaches them. A link from a server to a child is critical exactly when the child's subtree has no link back above that server, except the link the child came in on. Track the lowest number each subtree can reach and compare it with the server's own number.

## Questions that lead there

1. How would you test one link? Remove it and check whether every server is still reachable from server 0. Why is doing that for every link slow?
2. In a depth-first walk, what does each link from a server to a child lead to? Is every link either a child link or a link back to an ancestor?
3. If a child can reach back to its parent through a different link, is the child link still critical?
4. What is the highest number a child's subtree can reach that is still below its parent's number? What does that tell you about the link?
5. Why must the comparison be strict? What happens to a link in a ring of servers when the comparison allows equality?

## Traps

- **Not skipping the parent link.** Ask: "When a child reaches back to its parent, is that a second route?" Let them run `tree-branch`.
- **Using >= instead of >.** Ask what the start server's number is, and whether a ring has a critical link. Let them run `square-cycle`.
- **A recursive walk on a long line.** Ask how deep the walk goes on a line of 100,000 servers. Let them run `long-line`.

## Prerequisites

- Graphs as adjacency lists and depth-first search.
- Keeping a minimum over the results of child calls.
