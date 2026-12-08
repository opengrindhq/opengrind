## Pattern

Two walkers on one chain, one fast and one slow. On a straight chain they never meet again. On a loop they must.

## Key insight

A walker that reaches an empty link has no loop above it. If the list does loop, the fast walker gets into the loop first and gains one node on the slow walker at each step, so it has to catch up.

## Questions that lead there

1. What does it mean to come back to a node you have already passed?
2. Could you remember every node you have passed? What would that cost you?
3. Can two different nodes hold the same value? What does that tell you about comparing values?
4. Suppose two walkers start at the head, one moving a single step and the other two. What happens if the list ends?
5. What happens if the list does loop? Can the faster walker ever jump over the slower one?

## Traps

- **Comparing values.** Ask: "Can two different nodes hold the same number?" Let them run `repeat-values`.
- **Only checking for a loop back to the head.** Ask where a loop has to close. Let them run `tail-to-middle-trap`.
- **Crashing on the empty list.** Ask what the walk does when there is no first node. Let them run `empty`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node.
