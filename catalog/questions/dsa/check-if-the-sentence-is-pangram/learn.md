## Pattern

One read of the sentence, with a set of the letters seen so far.

## Key insight

A repeat adds nothing to a set, so the size of the set is how many letters of the alphabet have been seen. When it reaches 26, no letter is missing. The length of the sentence never decides the answer.

## Questions that lead there

1. Show `question`. How would you check this by hand, with no cleverness at all?
2. Show `each-letter`, then go through its stages. How much of the sentence does the search for y read? How much does the search for z read?
3. How many times might the same sentence be read in all?
4. What does each search pass over that a later search will need?
5. If you read the sentence only once, what must you remember about the letters behind you?
6. Show `seen-repeat`, then step through it. What does the second b change?
7. A sentence has 26 letters. Is it a pangram? Show `length-trap` once they have answered.
8. Could you stop before the end of the sentence? When is that safe? Show `late-letters`.

## Traps

- **Checking only the length.** Ask: "A 26-letter sentence can have a repeat. What is missing then?" Let them run `doubled-y`.
- **Reading only the first 26 letters.** Ask: "Where can the last missing letter turn up?" Let them run `noise-then-alphabet`.
- **Comparing with 25.** Ask: "How many letters must be seen before the answer is true?" Let them run `example-2`, which holds every letter but z.

## Prerequisites

- Using a set, or a list of flags, to remember what has been seen.
- Reading a string one letter at a time.
