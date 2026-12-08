## Pattern

Check that a supply covers a demand, where each item in the supply can be used once.

## Key insight

Each letter in the note needs its own letter from the magazine. Counting how many of each the magazine holds turns that into a check on numbers. Taking one off the count for each note letter, and stopping when a count runs out, is then enough.

## Questions that lead there

1. How would you check one letter of the note against the magazine?
2. If the note has the letter a three times, what must the magazine have?
3. Why is "the letter is somewhere in the magazine" not enough?
4. How many different letters can there be? What does that mean for the space you need?
5. What do you learn from the first letter that runs out?

## Traps

- **Checking only that a letter exists.** Ask: "How many times may a magazine letter be used?" Let them run `repeat-needs-count`.
- **Comparing lengths.** Ask: "Does the magazine have the right letters, or only enough of them?" Let them run `length-trap`.
- **Answering before the whole note is checked.** Ask: "What if only the last letter of the note is missing?" Let them run `note-longer`.

## Prerequisites

- Strings and looping over their characters.
- Arrays or maps used as counters.
