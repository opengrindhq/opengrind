## Pattern

Check the joins between neighbouring pieces of a string, including the join that wraps around.

## Key insight

Each space is a join between two words, and a circular sentence needs the letters on both sides of every join to match. The sentence also has to wrap from its last letter back to its first, and that join is not marked by a space.

## Questions that lead there

1. At each space, which two letters meet?
2. Is there a join in the sentence that has no space?
3. What happens to the first and last letters if the sentence is one word?
4. Does the statement treat uppercase and lowercase letters as the same?

## Traps

- **Missing the wrap.** Ask: "Which letters does the last word link to?" Let them run `trap-missing-wrap`.
- **Ignoring case.** Ask: "Does the statement say B and b are the same?" Let them run `trap-case`.

## Prerequisites

- Indexing characters in a string.
- Reading a string in one pass.
