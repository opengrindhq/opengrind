## Pattern

Frequency counting: count every item in one pass, then go along the counts to answer.

## Key insight

Every copy of a character gives the same count, so each character needs counting only once. One pass does that for all of them. The counts are started in the order the characters first appear, which is the order the answer needs.

## Questions that lead there

1. Show `question`. How would you find out how many times the character at position 1 appears?
2. Do that for every position. Show `count-again`, then step through it.
3. The last three positions are grey. What did their passes find out? How many reads is that for 100,000 characters?
4. So how often does each character need counting? What could you remember while reading, so that one pass is enough?
5. Show `count-once` and step through the first pass. Why can't we report a character while we are still reading?
6. All of `s` is read. Which counts do we report, and in what order? Step through the rest.
7. Where does a new count go, and why does that give the right order?
8. What comes back when nothing repeats?
9. Could we count only copies that touch, and skip the counts we keep? Show `side-by-side`, then step through it.

## Traps

- **Counting only copies side by side.** Ask: "Must the copies of a character touch?" Let them run `mississippi-typical`.
- **Sorting the answer.** Ask: "What order does the task ask for?" Let them run `first-seen-order`.
- **Reporting every count.** Ask: "Should a character that appears once be in the answer?" Let them run `alphabet-run`.
- **A plain object in JavaScript.** Ask: "In what order do its keys come out when some are digits?" Let them run `example-3`.

## Prerequisites

- Reading a string one character at a time.
- A map from keys to values, such as a Python dictionary.
