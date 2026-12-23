## Pattern

Count with a hash map, then rank the different words with one sort key that holds both rules.

## Key insight

Once the counts are done, the order between any two words is fixed. The key `(-count, word)` puts higher counts first and settles ties by the alphabet, so one sort places every word and the first k are the answer.

## Questions that lead there

1. Show `question`. Could you name the most frequent word after reading only half the list?
2. What would you keep while you read, so that each word is handled once? Show `count`, then step through it.
3. What order are the piles in now? Is that the order the answer needs?
4. With the counts done, how would you find just the first word of the answer?
5. And the next one? Show `scan`, then step through it.
6. Compare the rows. What did the second look learn that the first one didn't know?
7. If the order never changes, how could you settle it once?
8. A sort puts small things first. How can a higher count become a smaller number? Show `key`, then step through it.
9. When does the second part of the key matter?
10. Where is the answer in the sorted list? Show `take`, then step through it.
11. Three words had count 1, but one place was left. Why did `eggs` get it?

## Traps

- **Ties left in the order first seen.** Ask: "Two words appear equally often. Which one does your code put first, and why?" Let them run `trap-first-seen`.
- **Reversing the whole sort.** Ask: "The reverse fixes the counts. What does it do to the alphabet?" Let them run `trap-reversed-ties`.
- **Sorting the list itself.** Ask: "How many times would milk be in your sorted list?" Let them run `example-4`.

## Prerequisites

- Counting with a dictionary or map.
- Sorting with a key of your own, and how two pairs are compared.
