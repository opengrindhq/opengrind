## Pattern

Group items with a hash map, using a key that is the same for every item that belongs together. Then keep the groups that are big enough.

## Key insight

Two files are duplicates exactly when their contents match, so the content is the key. Put each file's full path on the pile for its content. One lookup finds all the earlier files that match, and after one pass every pile with two or more paths is a group.

## Questions that lead there

1. Show `question`. Which part of a string tells you that two files are duplicates?
2. How do you get from one string to the full path and content of each of its files?
3. How would you find the groups with no cleverness at all? Show `every-pair`, then step through it.
4. Why is it safe to skip a file that already joined a group?
5. If every content is different, how many comparisons do 20,000 files need?
6. What is the same for all the files in one group, and different for every other file?
7. So where could you put a path, so that its duplicates find it without a search?
8. Show `piles`, then step through it. How many piles does each file touch?
9. When owl's pile has one path, can you throw it away at once? When can you?
10. Which piles do you return at the end?

## Traps

- **Asking for files from different directories.** Ask: "Does the statement say a duplicate must be in another directory?" Let them run `trap-same-folder`.
- **Matching by file name.** Ask: "Two files are both called 1.txt, and hold different text. Are they duplicates?" Let them run `trap-same-folder-mixed`.
- **Returning files with no duplicate.** Ask what a pile with one path means. Let them run `edge-lone-file`.
- **Reading only the first file of a string.** Ask how many files the string `lib 1.txt(k) 2.txt(k)` lists. Let them run `trap-same-folder`.

## Prerequisites

- Splitting a string on spaces, and cutting it at a character.
- Maps from a key to a list of values, and what a lookup costs.
