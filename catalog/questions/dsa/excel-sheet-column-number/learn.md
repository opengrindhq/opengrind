## Pattern

Reading a number written in digits from left to right, with one total that grows by a place at each digit. Here the digits are letters worth 1 to 26.

## Key insight

Lay the sheet out in rows of 26, A to Z. The column number of the letters in front is the number of full rows above. So the next total is the old total times 26, plus the new letter's value.

## Questions that lead there

1. Show `question`. Which column is Z, and which name comes next?
2. How many columns come before BA? So can the B in it be worth just 2?
3. In the number 30, what is the 3 worth, and why ten times more than in 3?
4. What plays the part of ten here? Show `by-place`, then step through it.
5. What does that method work out again for every letter?
6. Show `sheet-rows` with only the rows. What do the names in one row share?
7. How many full rows are above the names that start with B? How does that match B's own column number? Now show the rest.
8. If you know the column number of BZ, how do you get BZC? Show `grow`, then step through it.
9. What should the total be before any letter is read, and why?

## Traps

- **Adding the letters without their places.** Ask: "How many columns come before BA?" Let them run `double-b`: they get 4, not 54.
- **Giving Z the value 0.** It comes from taking each value modulo 26. Ask: "Which column is Z on its own?" Let them run `double-z`: they get 0, not 702.
- **Counting A as 0.** It comes from forgetting to add one to the letter's distance from A. Let them run `one-letter-a`.
- **Multiplying after adding the letter.** The last letter is then multiplied too. Let them run `one-letter-a`: they get 26, not 1.

## Prerequisites

- Place value in ordinary decimal numbers.
- Reading a string character by character, and turning a letter into its position in the alphabet.
