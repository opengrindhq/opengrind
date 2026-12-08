## Pattern

Counting values in a list, and finding the one that wins by more than half.

## Key insight

The majority value outnumbers all the other values put together. So if each different value cancels one matching value, the majority always has something left at the end.

## Questions that lead there

1. How many places must the answer fill? Can two values both fill that many?
2. If you know the answer, what do you know about the place in the middle of a sorted list?
3. What happens to a counter when you meet a value that differs from the candidate?
4. When does the candidate need to change?

## Traps

- **Taking the middle place.** Ask: "Where must the majority sit in an unsorted list?" Let them run `middle-index-trap`.
- **Returning the first repeat.** Ask whether the earliest repeated value has to be the most common one. Let them run `first-repeat-trap`.
- **A bare majority at the end.** The majority wins by one place and sits last, so every earlier value must cancel without losing it. Let them run `late-majority`.

## Prerequisites

- Counting values in a list, with a set or a dictionary.
- Sorting a list and reading its middle place.
