## Pattern

Undo the change instead of making it: take one letter off each target, and look up what is left in a hash set of the start words.

## Key insight

If a target came from a start word, taking the added letter away leaves that start word's letters. A target has at most 26 letters to try. Words never repeat a letter, so a word's letters fit in one number, a bitmask, and dropping a letter is one subtraction.

## Questions that lead there

1. Show `question`. Why does tacs count, and why doesn't cat?
2. If you built new words from the start words, how many would you have to make and compare?
3. Now take a target that does count. What happens if you take the added letter away again?
4. You don't know which letter was added. How many choices are there for one target?
5. What is left may be in another order than the start word. How can you compare them anyway? Show `drop-letters`, then step through it.
6. Why does abc stop before its last letter is tried?
7. What does each drop cost here, and which part of it only serves to forget the order?
8. Could one number say which letters a word has? Show `word-numbers`, then step through it.
9. Why can't two different sets of letters have the same number?
10. How do you drop a letter from that number? Show `subtract-letters`, then step through it.

## Traps

- **Counting a target once for each start word.** Ask: "Two start words can make this target. How many target words is that?" Let them run `two-starts-one-target`.
- **Counting a word with nothing added.** Ask: "Which letter did you add?" Let them run `example-3`.
- **Comparing without removing the order.** Ask what is left of xyzw without its w, and how the start word is spelled. Let them run `reordered-starts`.
- **Accepting any start word that fits inside the target.** Ask how many letters were added. Let them run `nothing-fits`.

## Prerequisites

- Strings, and going through the letters of a word.
- Sets: adding an item and checking whether one is there.
- Binary numbers, and what shifting a 1 to the left does.
