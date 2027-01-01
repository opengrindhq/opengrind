## Pattern

One pass over the text, remembering which letters have already gone by.

## Key insight

A repeat is a letter you have met before. Put each letter in lowercase, look for it among the letters already met, and add it if it is new. There are only 26 letters, so the memory never grows past 26.

## Questions that lead there

1. Show `question`. Is this text an isogram? How did you find the repeat?
2. How would you check it with no cleverness at all? Show `every-pair`, then step through it.
3. How many cells does one check settle?
4. When you start on a new letter, what do you read again that you have read before?
5. What would you need to remember so that you never read a character twice?
6. How many different letters could you ever have to remember?
7. Show `letter-boxes`, then step through it. What does an empty box tell you about all the letters before this one?
8. What should happen at the space?
9. Should you look in the box before or after you fill it?
10. Show `capitals-apart`, then step through it. Why does this version miss the repeat?

## Traps

- **Keeping letters as written.** Ask: "Does your code treat B and b as the same letter?" Let them run `bridge-tab-trap`.
- **Counting symbols as letters.** Ask: "What happens when two spaces go by?" Let them run `spaces-only`, then `digits-only`.
- **Filling before looking.** Ask: "What does a letter find if it was added a moment ago?" Let them run `single-letter`.
- **Comparing only neighbours.** Ask: "Must the two equal letters stand side by side?" Let them run `spaced-repeat`.

## Prerequisites

- Reading a string one character at a time.
- Turning a letter into lowercase, and testing whether a character is a letter.
- Sets: adding an item, and asking whether an item is in it.
