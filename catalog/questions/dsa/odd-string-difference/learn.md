## Pattern

Group items by a key, with a hash map. Turn each word into a value that is equal exactly when two words are alike, then count those values.

## Key insight

Every normal word has the same gap list, and there are at least two of them. So the odd word's list is the only one counted once.

## Questions that lead there

1. Show `question`. Do any two of these words share all their letters? Can they still be alike?
2. What are the gaps of the first word? Show `gap-lists`, then step through it.
3. Two words start on different letters but have the same gap list. What does the list leave out?
4. How would you find the odd word with no cleverness at all? Show `every-pair`, then step through it.
5. Why must every normal word find at least one match?
6. How many comparisons is that for 100 words? Which of them ask something we already know?
7. What could we write down about a gap list, so that one look settles a word? Show `count`, then step through it.
8. The table holds lists, not words. How do we get back to the word? Show `pick`, then step through it.

## Traps

- **Trusting the first word.** Ask: "What if the first word is the odd one?" Let them run `first-word-is-odd`.
- **Dropping the sign of a gap.** Ask whether `cba` and `xyz` step the same way. Let them run `five-words`.
- **Comparing only the first and last letters.** The steps in between can differ while the ends agree. Let them run `full-alphabet-gap`.
- **Wrapping round from z to a.** From `a` to `z` is 25 forward, not 1 back. Let them run `gap-of-minus-one-and-25`.

## Prerequisites

- Turning a letter into its place in the alphabet.
- Counting with a hash map.
- Which values can be a key in your language: a tuple or a text, often not a plain list.
