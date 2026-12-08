## Pattern

Build the answer one letter at a time, and let a simple rule choose each letter.

## Key insight

Always take from the bigger pile. The rule only fails when the last two letters already match that bigger letter. Then the other letter goes in. On valid counts the other pile still has a letter at that moment, so the rule never gets stuck.

## Questions that lead there

1. Take a equal to 4 and b equal to 2, and write the letters one at a time. What happens if you always take a?
2. When the bigger pile is in use, what do the last two letters tell you?
3. Once the bigger letter has been forced to switch, which pile is bigger now?
4. What does taking from the bigger pile do to the gap between the two piles?
5. What must be true about the two piles at the start for the rule to finish?

## Traps

- **Ignoring the last two letters.** Ask: "What does the string look like once the bigger pile is used in a row?" Let them run `ignored-run-trap`.
- **Alternating, then dumping the rest.** Ask: "What is left at the end, and how is it laid out?" Let them run `alternate-trap`.

## Prerequisites

- Greedy choices: a local rule that is safe at every step.
- Building a string one character at a time while looking back at the last two.
