## Pattern

Lift out the items that may move, sort them, and refill only their positions.

## Key insight

Digits and symbols never move, so the letters can be handled on their own. Once they are sorted, uppercase first, the next letter position always takes the next letter.

## Questions that lead there

1. Show `question`. Which boxes may change, and which must stay?
2. What would go wrong if you sorted the whole string?
3. Which letter belongs in the first letter position? How would you find it? Show `swap-in`, then step through it.
4. How much of the string is read again for each position? What does that cost for 100,000 letters?
5. What could you do once, so that the next letter is always ready?
6. Can a lowercase letter ever come before an uppercase one? Show `gather`, then step through it.
7. The groups are still in the sequence they were found. What has to happen before you write them back?
8. Show `refill` at its start. What is missing from the top row, compared with the answer?
9. What happens at a digit, and why must no letter be used up there? Step through `refill`.
10. Why does the top row run out exactly at the last letter position?

## Traps

- **Sorting with case ignored.** Ask which of a and A comes first when they count as equal. Let them run `case-tie-trap`.
- **Sorting the whole string.** Ask where the digits end up. Let them run `letters-with-digits`.
- **Putting the lowercase group first.** Ask which case leads the answer. Let them run `two-letters-mixed`.
- **Using up a letter at a digit or symbol.** Ask how many letters there are, and how many positions take one. Let them run `digit-between`.

## Prerequisites

- Strings, and building a new one from a list of characters.
- Character codes, and testing whether a character is a letter.
- Sorting a list, and what it costs.
