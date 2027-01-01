## Pattern

One pass over the tokens that remembers a single value: the last number read.

## Key insight

Each number only has to beat the number just before it. So one remembered number is enough, and words leave it unchanged.

## Questions that lead there

1. Show `question`. Which tokens matter, and which pairs of them do we compare?
2. Why can't we simply compare each token with the token before it?
3. How could you get the numbers side by side? Show `collect`, then step through it.
4. In the last step, which number was collected for nothing?
5. When you check a number, which earlier numbers do you need?
6. So what could replace the whole list?
7. What should happen to that one value when a word goes by? Show `one-walk`, then step through it.
8. What should it start as, so that the first number always passes?
9. When do we know the answer is true? Show `climb`.
10. What if the code compared the tokens without turning them into numbers? Show `as-text`, then step through it.

## Traps

- **Letting a tie pass.** Ask: "Is the second 4 bigger than the first?" Let them run `tie-pair`.
- **Comparing the tokens as text.** Ask which comes first in text order, "9" or "10". Let them run `text-trap-up`.
- **Never updating the remembered number.** Every number is then compared with the first one. Let them run `late-drop`.
- **Comparing only tokens that touch.** With a word in between, no pair is ever checked. Let them run `example-3`.

## Prerequisites

- Splitting a string on spaces.
- Turning a string of digits into an integer.
- A loop that returns early.
