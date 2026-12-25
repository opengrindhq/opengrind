## Pattern

Count how many copies of each letter there are, then build the result by sweeping over the alphabet, up and then down, until the counts run out.

## Key insight

Copies of a letter are identical, so only the number of copies left matters. With the counts kept in alphabet order, the next letter up or down is the next count that isn't zero. Nothing has to be searched for.

## Questions that lead there

1. Show `question`. By hand, what does the first climb take, and which letters stay behind?
2. You searched the letters that were left for each step up. What would that cost for a string of `n` letters?
3. Does it matter where in the string a copy sits? What is all you need to remember about each letter?
4. Show `sweeps`, then step through it. Why does the climb take only one b when there are two?
5. The climb ends at d. Where does the descent start, and why not at d?
6. How do you know that a sweep never misses a letter it should take?
7. When does the whole thing stop, and what happens if copies are left after a descent?
8. What does one round cost, and how many rounds can there be?

## Traps

- **Climbing every time.** Ask what must come right after the first climb. Show the climb-only picture, then step through it. Let them run `aabb-trap`.
- **Taking one smallest, then one largest.** Ask which letters are still waiting in the middle after two steps. Show the one-each picture, then step through it. Let them run `abbc-trap`.
- **Starting the descent below the letter the climb ended on.** Ask whether the same letter can come twice in a row. Let them run `xyzzy-trap`.
- **Stopping after one round.** Ask how many copies of one letter a round can take. Let them run `triple-same`.

## Prerequisites

- Counting how often each letter appears in a string.
- Looping over the alphabet in both directions.
- Building a string one letter at a time.
