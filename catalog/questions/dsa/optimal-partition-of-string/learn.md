## Pattern

Cut a sequence into pieces with a rule about what each piece may contain. Walk through it once, and cut only when the rule forces you to.

## Key insight

A piece must end as soon as its next letter would break the rule, and not before. Cutting sooner never helps, because the pieces after it then have more letters to cover.

## Questions that lead there

1. Read the first few letters. What tells you the piece has to end?
2. Where does the next piece start, and what goes into its set?
3. Could a cut made earlier than necessary ever lower the total?
4. What do you need to remember about the current piece to decide the next cut?
5. Does the answer depend on the longest piece, or on the number of cuts?

## Traps

- **Starting the new piece empty.** Ask what happens to the repeated letter. Let them run `triple-repeat`.
- **Counting one letter only.** Ask whether one cut between the a's also separates the b's. Let them run `paired-letters`.

## Prerequisites

- Sets and checking membership in a loop.
- Walking a string once and keeping a little state as you go.
