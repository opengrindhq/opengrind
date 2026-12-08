## Cut the leftmost copy, again and again

The most direct method follows the statement. While `part` is in the text, find its leftmost copy, cut it out, and join the two pieces. Each cut is correct by definition. With at most 1,000 characters, a search costs little, and the whole run stays fast at these limits. The cost is O(n²) in the worst case, since there can be up to n cuts, and each one rescans the text.

## Build on a stack and pop each copy

Read the text from left to right and keep the result so far on a stack. Push each character. Then look at the top of the stack. If its last `m` characters spell the part, where `m` is the length of the part, pop them off.

This works because a cut can only create a new copy that ends at the join. A join happens where the stack's top now sits, so checking the top after every push catches every copy at the moment it forms. Nothing older on the stack can change, so nothing else needs checking.

Walk through `s = "aabcbc"` with `part = "abc"`:

| Read | Stack after push | Top spells abc? | Stack after check |
|---|---|---|---|
| a | a | no | a |
| a | aa | no | aa |
| b | aab | no | aab |
| c | aabc | yes, pop 3 | a |
| b | ab | no | ab |
| c | abc | yes, pop 3 | (empty) |

The answer is the empty string, the same as cutting the copies one by one.

The stack version does an O(m) comparison for each of the n pushes, so it runs in O(n · m) time, with O(n) space for the stack.
