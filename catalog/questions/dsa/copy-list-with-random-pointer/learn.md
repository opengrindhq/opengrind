## Pattern

A lookup table from each original node to its copy, then a second pass that links the copies together.

## Key insight

A random link can point forward or backward in the list, so the copy it needs may not exist yet when you are making copies. Making every copy first, and recording which copy belongs to which original, puts every link one lookup away.

## Questions that lead there

1. If you copy the nodes in one pass, which links can you not set yet?
2. Why can the value not be used to find a copy?
3. What is the cheapest way to find the copy of an original node you have seen before?
4. What should a link that points at nothing become in the copy?
5. How many passes does the list need, and why is one not enough?
6. Can you avoid the table altogether? What would the copy look like if you placed each copy beside its original?

## Traps

- **Keying by value.** Ask: "What happens if two nodes hold the same value?" Let them run `same-values-trap`.
- **Forgetting empty links.** Ask: "What does your lookup return for a node that has no random link?" Let them run `all-null`.

## Prerequisites

- Linked lists and walking them node by node.
- Maps keyed by object identity rather than by value.
