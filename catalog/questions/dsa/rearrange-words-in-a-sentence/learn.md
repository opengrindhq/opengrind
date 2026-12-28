## Pattern

Bucket sort by a small number: each item goes straight to the bucket its number names, and the buckets are read in order.

## Key insight

A word's length already names its bucket, so no two words are compared. Words added to one bucket stay in the order they were read, so words of the same length keep their order for free.

## Questions that lead there

1. Show `question`. What decides where a word goes in the new sentence?
2. The two blue words have the same length. What must stay true about them?
3. Suppose you read the sentence once for each length. Which words does each pass take? Is the answer right?
4. How many times does that look at one word? How many looks does it need?
5. If you had an empty list for each length, where would you put the first word you read?
6. A second word of the same length arrives. Where in that list must it go? Show `fill-buckets`, then step through it.
7. In what order would you read the lists? Show `read-buckets`, then step through it. What does an empty list add?
8. Where was the capital at the start, and where is it needed at the end?
9. What if you move the words and leave the capital alone? Show `capital-left-on`, then step through it.

## Traps

- **Leaving the old capital on.** Ask: "The first word moved. What happened to its first letter?" Let them run `capital-moves`.
- **Forgetting the new capital.** Lowercasing every word is only half the fix. Ask what the first letter of the answer looks like. Let them run `example-1`.
- **Ordering equal lengths by the alphabet.** Ask which rule decides a tie. Let them run `example-1`, where the tied words are not in alphabetical order.
- **Swapping words to sort them.** A long-range swap can carry a word past another of the same length. Let them run `cat-and-mat`.

## Prerequisites

- Splitting a string on spaces, and joining words back together.
- A list of lists, and adding to the end of one of them.
- Changing a letter between capital and small.
