## Pattern

Compare two collections by how many of each item they hold, not by where each item sits.

## Key insight

Keep one count per letter, raised by s and lowered by t. A count above zero is how many of that letter t is short of, and a count below zero is how many s is short of. One step appends one letter, so it moves one count by one. The answer is the sum of the distances from zero.

## Questions that lead there

1. Show `question`. Which letters is t short of? Which letters is s short of?
2. If you shuffled the letters of either string, would the answer change?
3. How could you find the missing letters by scanning? How many comparisons could that take for two strings of 200,000 letters?
4. For one letter, which two numbers tell you how many steps it needs? How many different letters can there be?
5. Show `tally`, then step through it. What does a blue count say? What does an orange one say? Why did the count of m go back to zero?
6. What does one step do to the counts? Can one step help two letters at once?
7. Show `add-gaps`, then step through it. Which string gets each letter? Why do both strings end with the same length?
8. Could any plan use fewer steps?
9. Could you add up only the counts above zero? Show `only-into-t`, then step through it. Whose letters did the shortcut forget?

## Traps

- **Adding only the counts above zero.** Ask what happens to a letter that only t has. Let them run `extra-letter-in-t`.
- **Adding the counts with their signs.** Ask what a count of one and a count of minus one add up to, and how many steps they need. Let them run `two-different`.
- **Comparing position by position.** Ask whether a shuffled string still has the same letters. Let them run `rat-and-tar`.
- **Checking only whether a letter appears.** Ask what happens when a letter is in both strings, but not equally often. Let them run `three-a-one-a`.

## Prerequisites

- Strings, and reading them letter by letter.
- A list used as a count for each letter, found from the letter's place in the alphabet.
