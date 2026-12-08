## Pattern

Use one question to throw a person out, so that a single pass leaves one candidate to check.

## Key insight

If the candidate knows someone, the candidate is not the celebrity. If the candidate does not know someone, that someone is not the celebrity. Either way one person goes in each step. After one pass, one candidate is left, and it still has to pass a full check.

## Questions that lead there

1. If you test every person as the celebrity, how many look-ups does that take for 100 people?
2. Suppose person a knows person b. Can a be the celebrity? Can b be?
3. Suppose a does not know b. Can a be the celebrity? Can b?
4. After one pass, how many people could still be the celebrity?
5. What still has to be true of that one person before you can return them?

## Traps

- Stopping after the pass. Ask: "If everyone knows everyone, who is left as the candidate, and is that person a celebrity?" Let them run `edge-two-everyone-knows`.
- Moving the candidate in the wrong case. Ask: "When the candidate does not know someone, who can be dropped?" Let them run `edge-reversed-rule`.

## Prerequisites

- Reading a square matrix by row and by column.
- Saying why a single pass that drops one person per step is safe.
