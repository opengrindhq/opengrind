## Pattern

Direct placement: each item carries its own place as a number, so write it there instead of sorting.

## Key insight

The digits are the places from 1 to the number of words, and each is used once. So each word has one slot of its own, and you can write it there without comparing it to any other word.

## Questions that lead there

1. Show `question`. Which part of a word tells you where it goes?
2. How could you put the words in order with a sort? What should the sort compare?
3. What if you sort the whole words instead? Show `letters-first`, then step through it.
4. Now sort by the last character only. Show `sort-then-cut`, then step through it. What do you notice about each digit and the place under it?
5. Could two words ever want the same place? Could a place stay empty?
6. So what did the sort tell you that the digits hadn't?
7. If you had one empty slot for each word, what would you do with the first word you read?
8. Digit 1 belongs in which slot, if slots count from 0? Show `place`, then step through it.
9. What is left to do once every slot is full?

## Traps

- **Sorting the whole word.** Ask: "Which part of the word decides its place?" Let them run `alphabet-trap`.
- **Trusting an example with a capital.** The wrong sort can pass when the capital belongs first. Let them run `upper-first-trap`, where it belongs second.
- **Off by one.** Using the digit itself as the slot number runs past the end. Let them run `single-letter`.
- **Leaving the digit on.** Ask what the output should look like. Let them run `typical-three`.

## Prerequisites

- Splitting a string on spaces, and joining words back together.
- Lists, and writing to a position counted from 0.
- Sorting a list by a chosen key.
