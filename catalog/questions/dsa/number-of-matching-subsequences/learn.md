## Pattern

Many short words checked against one long string, where the work should be shared.

## Key insight

Each word waits for one letter at a time. Rather than walk the whole string for each word, walk the string once and let each letter wake up only the words waiting for it. A word moves to its next letter, and it finishes when its last letter is matched.

## Questions that lead there

1. For one word, how do you check it against s? How much of s do you read?
2. Multiply that by the number of words. Is there any repeated work?
3. At any moment, what is each unfinished word waiting for?
4. When a letter of s arrives, which words does it affect?
5. After a word takes that letter, what does it wait for next?

## Traps

- **Checking letters without order.** Ask: "Would the word tap be made from planet if the letters came in another order?" Let them run `letters-in-wrong-order-trap`.
- **Sharing one pointer across words.** Ask: "Where must every word start in s?" Let them run `shared-pointer-trap`.
- **Using one letter twice.** Ask: "Can one a in s make two a's in a word?" Let them run `repeat-letter-trap`.

## Prerequisites

- Walking a string with an index.
- Lists of positions and binary search, at least as a black box.
- Dictionaries of lists.
