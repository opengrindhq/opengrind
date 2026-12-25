## Pattern

Turn each item into the form you want to compare, then count the distinct forms with a hash set.

## Key insight

The answer counts different codes, not different words. The pieces are joined with nothing between them, so several words can give one code. Build each word's code and put it in a set. The set keeps one copy of each, so its size is the answer.

## Questions that lead there

1. Show `question`. What string does tea turn into?
2. Can two different words give the same string? Show `join`, then step through it.
3. After ei is finished, can you tell from the code alone which letters made it?
4. So what do we count, the words or the codes?
5. With only a list, how would you know whether a code is new? Show `scan`, then step through it.
6. The words tea and ate have the same letters. Why do they fill different columns?
7. If every code is new, what does each word have to be compared with?
8. What kind of collection keeps one copy of each code, and finds it without a scan? Show `lookup`, then step through it.
9. How much work does one word cost now?

## Traps

- **Counting words.** Ask: "Can two different words give the same code?" Let them run `same-code-trap`.
- **Ignoring the order of the letters.** Ask whether ab and ba give the same code. Let them run `anagram-trap`.
- **A space between the pieces.** Ask what ee and i turn into when the pieces are kept apart. Let them run `same-code-pair`.
- **Adding one for every word.** Ask what a repeated word should add to the count. Let them run `repeated-word`.

## Prerequisites

- Strings, and building one by adding to its end.
- Sets: adding an item, and reading the size.
