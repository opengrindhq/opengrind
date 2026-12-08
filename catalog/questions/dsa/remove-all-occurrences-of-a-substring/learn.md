## Pattern

Build the result as you read, and check the end of what you have built each time you add a character.

## Key insight

A cut joins the text before it to the text after it. The only new copy a cut can create ends at the join. So if you check the end of the result after every character you add, you see every copy as soon as it forms, and nothing is missed.

## Questions that lead there

1. If you cut one copy, what sits on either side of the gap now?
2. Can that join create a copy that did not exist before? Where does it end?
3. If you keep the result so far in a list, which characters must you look at after each addition?
4. What happens to the list after you remove a copy? Does anything need checking again?
5. Why is one call to a replace function not enough here?

## Traps

- **One replace.** Ask: "After the first cut, does a new copy form? Does one pass see it?" Let them run `cut-creates-match`.
- **Searching on from the cut.** Ask: "The cut joined text from before the spot you resume at. Can you still see that?" Let them run `cut-creates-match`.
- **Overlapping copies.** Ask: "In ababa, which copy of aba is cut first, and what is left?" Let them run `overlapping-copies`.

## Prerequisites

- Strings as sequences of characters, and substring checks.
- A stack, and what pushing and popping do to its top.
