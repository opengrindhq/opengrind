## Pattern

Group by key with a hash map: one total for each string, filled in a single pass. Then keep the totals that matter and sort.

## Key insight

Each pair names the string it belongs to. So its integer can go into that string's total right away, and no pair is ever read again.

## Questions that lead there

1. Show `question`. What is the total of pear? Should pear be returned?
2. How would you work out the answer with no cleverness, one string at a time? What does each string cost?
3. With 100,000 pairs and every string different, how many reads is that?
4. While you add up one string, what happens to the integers of the others? Could you use them right away?
5. Where would you keep a total, so you can go straight to it from its string? Show `add-up`, then step through it.
6. A total reaches zero halfway through. Can we be sure that string is out?
7. After the last pair, which strings do we keep, and in what order do we return them? Show `keep`, then step through it.
8. Would it be the same to keep the totals above zero? Show `only-positive`, then step through it.
9. Which part takes the most time now: the adding or the sorting?

## Traps

- **Keeping only totals above zero.** Ask: "Is a total of -2 zero?" Let them run `negative-only`.
- **Dropping a string for good when its total reaches zero.** Ask: "Could a later pair change it?" Let them run `partial-zero-trap`.
- **Dropping a string because one of its integers is zero.** Ask what the 0 does to the total. Let them run `zero-value-nonzero-total`.
- **Returning the strings in the order they first came.** Ask what order the answer needs. Let them run `unsorted-keys`.
- **Trimming spaces.** Ask whether two strings that differ only by a space are the same string. Let them run `whitespace-keys`.
- **A 32-bit total in C++ or Java.** Ask how large a total can get, and what a total of 4,294,967,296 becomes in 32 bits. It becomes 0. No test here catches this one, so work it out on paper.

## Prerequisites

- Reading two lists side by side in one loop.
- A hash map: storing a number under a key and looking it up.
- Sorting a list of strings.
