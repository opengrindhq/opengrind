## Pattern

Greedy matching against a repeating pattern: each letter takes the next place that fits, and the places passed over are counted.

## Key insight

The finished string is `abc` again and again, so only one letter can be due at any moment. Land each letter of the word on the next box that holds it. The boxes passed over are the letters to insert. Waiting for a later box passes 3 more and never helps the letters after it.

## Questions that lead there

1. Show `question`. What do all valid strings look like? If you knew how long the finished string is, how would you get the answer?
2. How could you find the shortest valid string that holds the word, without any trick? Show `lengths`, then step through it.
3. Compare two tries. Which letters land in the same boxes both times? What is done again for nothing?
4. So walk once along a row that never ends. The letter you read appears in many boxes. Which one should it take? Show `gaps`, then step through it.
5. What would you lose by waiting for a later box? Could it help a letter that comes after?
6. What do the boxes you passed over stand for?
7. The word has ended. Is the string always finished?
8. How little do you need to remember between two letters? Show `around`, then step through it.
9. The letter read comes before the due one in `abc`. What does the subtraction give, and how do you fix it? Show `no-turn` for what happens if you don't.

## Traps

- **Counting nothing when the letter is behind the due one.** Ask: "c is due and you read a. What must be written before that a?" Let them run `wrap-trap`.
- **Forgetting the end of the last block.** Ask what is still missing after the last letter. Let them run `single-a`.
- **Treating a repeated letter as part of the same block.** Ask how many letters stand between one a and the next. Let them run `two-as`.
- **A remainder that stays negative.** In C++, Java and JavaScript the remainder of a negative number is negative or zero. Let them run `two-bs`.

## Prerequisites

- Reading a string one letter at a time.
- The remainder after a division, and what it does below zero.
