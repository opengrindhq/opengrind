## Pattern

Count with a hash map: one pass over neighbouring pairs, adding one to a count each time a pair matters.

## Key insight

A pair that starts with the key adds one to exactly one number, the one right after it. So one read of the pairs gives every count at once.

## Questions that lead there

1. Show `question`. Which numbers here sit directly after the key? Does the 9?
2. How would you check one number, say 3, by reading the array?
3. How would you find the answer with no cleverness at all? Show `recount`, then step through it.
4. What is the same about every row of that grid?
5. For 1,000 numbers, about how many pairs does that read in all?
6. Look at one pair on its own. Which number's count can it change?
7. So what could you write down as you read each pair, to never read it again?
8. Which pairs can you pass over? Show `tally`, then step through it.
9. Once every pair is read, what is left to do?
10. What happens when the key is the last number? What if two keys sit side by side?

## Traps

- **Counting a number wherever it appears.** Ask: "What sits just before each of those?" Let them run `trap-many-nines`.
- **Not letting the key follow itself.** Ask what comes right after the first of two keys in a row. Let them run `repeat-key-follows`.
- **Reading past the end.** The last number has nothing after it. Let them run `key-last-too`.

## Prerequisites

- Arrays, and reading a number together with the one after it.
- A hash map: storing a count under a number and adding to it.
