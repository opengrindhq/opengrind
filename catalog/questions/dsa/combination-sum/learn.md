## Pattern

Build answers one choice at a time, and cut a branch as soon as it cannot reach the goal. Make the order of choices fixed so each answer is built once.

## Key insight

Once the candidates are sorted, a branch can stop as soon as the next candidate is too big. And if each choice may only look at candidates from its own position onward, the same set of numbers is never built in two orders, yet a candidate may still be reused.

## Questions that lead there

1. Write the brute force. What does a partial answer need to remember?
2. After a pick, what is left to reach the target, and which candidates may still be used?
3. If the candidates are sorted, what does it mean when one is too big?
4. If you always try the candidates in the same order, what does that stop you from building twice?
5. If the same candidate can be picked again, which position should the next choice start from?
6. How do you undo a pick so the next branch starts clean?

## Traps

- **Using a candidate once.** Ask whether the problem lets a number repeat. Let them run `reuse-needed`.
- **Trying every candidate at each level.** Ask how many times the set 2, 3, 5 would appear. Let them run `orders-trap`.
- **Forgetting the empty answer.** Ask what to return when no combination reaches the target. Let them run `no-answer`.

## Prerequisites

- Recursion, and how a call stack keeps partial work.
- Lists that grow and shrink as a search goes deeper and comes back.
