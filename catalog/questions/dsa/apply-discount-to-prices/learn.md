## Pattern

Split the text into words, rewrite each word by its own rule, and join once at the end.

## Key insight

Each dollar keeps 100 minus the discount in cents. So price times that number is the new price in cents, a whole number with nothing to round.

## Questions that lead there

1. Show `question`. Which words changed, and what do they have in common?
2. Why did `5$` and `$7x` stay? Say the full rule for a price.
3. Suppose you know the new price. How would you put it back into the sentence? Show `copy-again`, then step through it.
4. How much of the text in each step was new? What does that cost with 33,000 prices?
5. Now one price. After 65 percent off, how many cents are left of one dollar? Of 3 dollars?
6. How do you get the dollars and the cents out of 105 cents? Show `one-price`, then step through it.
7. What must be written when 5 cents are left over? And when none are?
8. How can you change many words and copy the text only once? Show `in-one-pass`, then step through it.

## Traps

- **Taking any word with a dollar sign and digits.** Ask where the sign must stand. Let them run `dollar-after-digits`.
- **Dropping the zeros of a whole-dollar price.** Ask how many digits must follow the point. Let them run `whole-dollar-prices`.
- **Forgetting to pad the cents.** Ask how 3 cents are written. Let them run `cheap-and-dear`.
- **Letting a lone dollar sign through.** Ask how many digits a price needs. Let them run `lone-dollar`.
- **Replacing the price's text everywhere.** Ask what happens to a longer word that contains it. Let them run `dollar-decoy-run`.
- **Cutting off a floating-point amount.** Ask whether every fraction is stored exactly. Let them run `mixed-words`.

## Prerequisites

- Strings: splitting at spaces, taking the part after the first character, joining.
- Integer division and remainder.
