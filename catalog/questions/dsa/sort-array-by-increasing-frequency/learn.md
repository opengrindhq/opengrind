## Pattern

Count first, then sort by a key with two parts: the count, then the value with its sign flipped.

## Key insight

One pass gives every count, and the counts never change after that. So the whole order is one sort. The count decides where a value goes, and the flipped value settles ties and keeps copies together.

## Questions that lead there

1. Show `question`. Which number should come first here, and what did you need to know to say so?
2. Can you place any number before you have read the whole list?
3. How could you find every count without scanning the list again for each number? Show `count`, then step through it.
4. Look at the final piles. Which places can you fill now, and which can't you?
5. What would you get by sorting on the count alone? Show `count-only`, then step through it.
6. Why did the copies of 5 get split up?
7. Can one sort compare two numbers by two things? Which one should it look at first?
8. A sort puts small keys first. How do you make the larger number have the smaller key?
9. Show `key`, then step through it. Why can no other number land between two copies of 5?

## Traps

- **Sorting by count alone.** Ask what happens to 5, 7, 5, 9, 7, 9, where every value appears twice. Let them run `interleaved-ties`.
- **Ties smallest first.** Ask which value should come first when two counts match, and which one has the smaller key. Let them run `ties-by-value`.
- **Reversing the whole sort to get larger values first.** Ask what the reverse does to the counts. Let them run `climbing-counts`.

## Prerequisites

- A hash map that counts occurrences.
- Sorting a list with a key or a comparison function.
