## Pattern

One pass over the string, asking a set whether each letter was already passed.

## Key insight

A letter already in the set is a second occurrence. We go from left to right, so the first one we meet has the smallest index. We can stop there: any other second occurrence comes later.

## Questions that lead there

1. Show `question`. Which letters appear twice, and which of them gets to its second occurrence first?
2. How would you check that a letter is a second occurrence, with no cleverness at all?
3. Show `compare-earlier`, then step through it. Why can we stop at the first match and leave the last rows blank?
4. How many letters can you read before one must match an earlier one?
5. Does a letter need to know where its match is, or only that there is one?
6. What could you keep, so that one question covers every earlier letter?
7. Show `ask-once`, then step through it. When a lookup finds nothing, what does it settle?
8. Should a letter join the set before or after it asks? Try both on `kmpm`.
9. Suppose you count every letter first. Show `counts-forget`, then step through it. What do the finished counts no longer tell you?

## Traps

- **Counting first, then choosing from the front.** Ask: "Does the letter that starts first always appear a second time first?" Let them run `early-repeat-trap`.
- **Choosing the highest count.** Ask: "Does a third occurrence matter here?" Let them run `triple-repeat-trap`.
- **Adding before asking.** Ask: "What does the set say about a letter that was just added?" Let them run `example-1`.

## Prerequisites

- Strings, and reading one from left to right.
- Sets: adding a letter, and asking whether a letter is in it.
