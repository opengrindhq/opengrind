## Pattern

Direct placement: each item carries its own new position, so write it there.

## Key insight

The number at position i says where the letter at i goes. So one write per letter fills the whole result, with no search and no sort.

## Questions that lead there

1. Show `question`. The box under the l holds 2. What does that tell you about the l?
2. If you keep each letter with its number, how could you get the letters in the right order? Show `sort-then-read`, then step through it.
3. Compare the sorted positions with the small place numbers under them. What do you notice?
4. So what did the sort find that you didn't already know?
5. How would you place one letter without looking at any other? Show `place`, then step through it.
6. The slots fill in a jumbled order. Can two letters ever land in the same slot? Can a slot stay empty?
7. What if the code fills slot i with the letter at position indices[i]? Show `backwards`, then step through it.
8. What if you swap letters inside one list instead? Show `swap-letters`, then step through it. When does a green letter lose its place?

## Traps

- **Reading the list the wrong way round.** Ask: "Does the number say where this letter goes, or which letter this slot takes?" Let them run `three-cycle`.
- **Swapping letters but not their numbers.** Ask: "Which letter was this number meant for, and is it still here?" Let them run `rotated-word`.
- **Testing only with swaps and reversals.** Ask: "Would the backwards reading also pass this test?" On `two-swaps` it does. On `three-cycle` it doesn't.

## Prerequisites

- Reading and writing a list by position, counting from zero.
- Building a string by joining a list of letters.
- What sorting costs compared with a single pass.
