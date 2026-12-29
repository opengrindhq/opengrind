## Pattern

Count groups with a hash set, using a key that is the same for every item in a group and different for every other item.

## Key insight

A swap never moves a letter between an even position and an odd one, and inside each kind of position the letters can take any order. So the sorted even letters and the sorted odd letters, kept apart, are the same for two words exactly when the words are alike.

## Questions that lead there

1. Show `question`. Which letters of mate can trade places, and which can't?
2. How would you check, by hand, whether one word can become another? Show `swapping`, then step through it.
3. In that picture, aabb and abab have the same letters. Why can't the last a get to where it's needed?
4. How would you count the groups with that check alone? Show `every-group`, then step through it.
5. Why is it enough to try the first word of a group?
6. How many tries could there be for 1,000 words with no two alike?
7. What could you work out from one word alone, so that alike words get the same result? Show `whole-word`, then step through it. What did that key forget?
8. When you make a move, what stays the same about the blue letters? And about the orange ones?
9. Can swaps put the blue letters in any order at all? What does that say about two words with the same blue letters and the same orange ones?
10. Show `two-part`, then step through it. How many other words does each word look at now?

## Traps

- **Sorting the whole word.** Ask: "Can an a at position 2 ever get to position 1?" Let them run `parity-trap`.
- **Keeping only the even letters.** Ask what tells aaaa and aaab apart. Let them run `one-letter-families`.
- **Forgetting which part is which.** The same two parts can stand the other way round. Let them run `anagram-not-alike`.
- **Counting words, not different keys.** Ask what two copies of one word add to the count. Let them run `twin-letters`.

## Prerequisites

- Sets, and what adding a value and looking one up cost.
- Sorting the letters of a string.
- Telling even positions from odd ones with the remainder by 2.
