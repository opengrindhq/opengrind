## Pattern

Count different things by keeping one copy of each in a hash set, then reading its size.

## Key insight

To know whether a pair is new, you don't need to look back at every earlier position. You only need to remember which pairs came before. A set does that: a new pair makes it grow, and a repeat changes nothing. Each string is counted on its own, so each starts with an empty set.

## Questions that lead there

1. Show `question`. How many pairs of neighbours does this string have? Why one fewer than its letters?
2. Which of those pairs come back later?
3. At one position, how could you tell whether its pair came before, using only the string?
4. Show `look-back`, then step through it. Which rows are the longest, and why?
5. Those rows keep reading the same earlier pairs. What could you remember instead?
6. Show `one-copy`, then step through it. When does the set grow, and when does it stay the same?
7. Why is the size of the set the answer, and not the number of positions?
8. Now there are several strings. Could they share one set? Show `kept-between`, then step through it. What went wrong at the last string?

## Traps

- **Counting every position.** Ask how many different pairs zzzzzz has. Let them run `all-same-pair`.
- **Skipping pairs of equal letters.** Ask whether zz is a pair of neighbours. Let them run `all-same-pair`.
- **One set for the whole list.** Ask what the set still holds when the next string starts. Let them run `mixed-batch`.
- **Treating ab and ba as one pair.** Ask whether order matters. Let them run `example-3`.

## Prerequisites

- Reading a string by position, and taking a piece of it.
- Sets: adding an item, and reading the size.
