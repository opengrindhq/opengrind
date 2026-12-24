## Pattern

Finding text that appears more than once by putting every suffix in dictionary order, so that equal fronts stand together.

## Key insight

A piece that appears twice is a front shared by two suffixes. In dictionary order, every row between two rows that share a front begins with that front too. So the longest shared front is always found between two neighbouring rows.

## Questions that lead there

1. Show `question`. May the two copies share letters? Can both start at the same place?
2. How would you find the answer with no cleverness at all? Why start from the longest length? Show `every-length`, then step through it.
3. What does that cost for 30,000 letters? Count the lengths, the pieces and the letters in each.
4. Forget lengths. Stand at the start of each copy and read on to the end of the string. What do the two texts have in common?
5. How could you line up all those texts so that two with the same front stand close together?
6. Show `neighbours` at its start. Which pairs of rows do you have to compare? Step through it, and ask at each cross why that pair can't win.
7. Comparing two whole suffixes can take 30,000 steps. If every suffix is already ranked by its first two letters, how would you rank them by four? Show `rounds`, then step through it.
8. Two rows share three letters. Drop the first letter of each. What do you know about the next start? Show `carry`, then step through it.
9. What does each part cost, and which part costs the most?

## Traps

- **Comparing each position with the next one in the string.** Ask: "Do the two copies have to start side by side?" Let them run `far-copies`.
- **Forbidding the copies to share letters.** Ask what the statement allows. Let them run `overlap-only`.
- **Going up from the shortest length and returning the first repeat.** A short piece that repeats says nothing about longer ones. Let them run `period-six`.
- **Carrying the whole count to the next start.** Dropping the first letter of both suffixes loses one letter from the front they share. Let them run `example-2`.

## Prerequisites

- Strings, substrings and sets.
- Sorting with a key of two numbers.
- Dictionary order: a text comes before any longer text that begins with it.
