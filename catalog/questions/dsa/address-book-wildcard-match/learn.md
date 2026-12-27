## Pattern

One pass over a list of records, leaving a record at its first field that differs and the list at its first match.

## Key insight

One field that differs rules out its address, and one address that matches settles the answer. An empty query field accepts any value, so it can never rule an address out.

## Questions that lead there

1. Show `question`. Which fields does this query care about, and which does it leave empty?
2. Take the first stored address only. How do you decide whether it matches?
3. One field is equal. Can you say yes yet?
4. One field differs. Do you need to read the other fields of that address?
5. The query field is empty. Can the stored value there ever rule the address out?
6. The first address fails. What does that tell you about the second? Show `first-match`, then step through it.
7. One address matches. Is there any reason to read on?
8. When is it safe to return false? Show `all-fail`, then step through it.
9. How many comparisons does one address need at most? And the whole book?

## Traps

- **Comparing an empty query field as text.** Stored fields are never empty, so nothing would match. Ask what an empty field should accept. Let them run `wildcard-trap`.
- **Saying yes at one equal field.** Ask whether the right number is a match when the state differs. Let them run `single-miss`.
- **Answering from the first address alone.** Ask what happens when the match is the second address. Let them run `state-only-differs`.
- **Trimming spaces before comparing.** Ask what "exact" means for a leading space. Let them run `leading-space`.

## Prerequisites

- Lists of lists, and reading a field by its position.
- Comparing strings for equality.
- Leaving a loop early.
