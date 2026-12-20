## Pattern

Split the list at its middle with fast and slow pointers, reverse the back half in place, then weave the two halves together one node from each.

## Key insight

The answer takes the back nodes last one first. Reversed, the back half lists them in exactly that order, so the answer is a plain alternation of two lists, and reversing needs only links, no extra memory.

## Questions that lead there

1. Show `question`. Which node comes second in the answer? Why is it the hardest one to reach from head?
2. If you place one back node at a time, how do you find the last node? Show `walk` and step through it. How many hops does that cost over the whole list?
3. With every node in an array, how would you write the links? Show `ends` and step through it. What does the array cost in memory?
4. Say the answer of the first example out loud. In what order do the back nodes appear?
5. How do you find the middle of a list without counting it first? Show `middle` and step through it. Where does slow stop on an odd count, and where on an even one?
6. Why must the front half be cut off at the middle?
7. Show `reverse` and step through it. Which link must you save before you turn one?
8. Show `weave` and step through it. Which node does second link to, and why must it be saved first?
9. What happens if you skip the reverse? Show `forwards` and step through it.
10. How many times is the list walked in all, and how much extra memory is used?

## Traps

- **Taking the back half forwards.** Ask which node must follow the first one. Let them run `even-count`.
- **Walking to the tail for every node.** Ask how many times the list gets walked. Let them run `large-random`, which is too slow.
- **Leaving the front half connected.** Ask where the middle node points after the split. Let them run `odd-count`: reading the result never ends.

## Prerequisites

- Walking a linked list and changing its links without losing the rest.
- Fast and slow pointers.
- Reversing a linked list in place.
