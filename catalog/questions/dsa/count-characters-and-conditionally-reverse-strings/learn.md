## Pattern

Membership lookup: put the letters you will ask about in a hash set, then ask once for each position.

## Key insight

Each position needs only a yes or a no: is this letter in `chars`? A set answers that in one step, and it drops the repeats in `chars` for us.

## Questions that lead there

1. Show `question`. Which letters of apple are counted? What happens to apple?
2. What is the count for kiwi? Is that even or odd?
3. How would you check one letter against `chars` with nothing but a loop? Show `search-chars`, then step through it.
4. When the letter is found, why should the search stop there?
5. What did x and y cost in that picture? What gets repeated for every letter?
6. Do we need to know where in `chars` a letter is, or only whether it is there?
7. What could hold the letters so that one question is enough? Show `ask-the-set`, then step through it.
8. Why does the set hold two letters when `chars` has three?
9. Each word now has a count. What do you do with it? Show `by-word`, then step through it.

## Traps

- **Adding up each entry of `chars`.** A letter listed twice then counts twice. Ask what the word abc gives when `chars` is a and a. Let them run `duplicate-chars-trap`.
- **Counting different letters of the word.** Ask how many positions of three hold an e. Let them run `three-words`.
- **Reversing on an even count.** Ask what should happen to a word with no match. Let them run `no-match`.
- **Not starting the count again for each word.** Ask what the count is before the first letter of the second word. Let them run `swap-pair`.

## Prerequisites

- Loops over a list and over the letters of a word.
- The remainder after dividing by two, to tell even from odd.
- What a hash set is: it keeps each value once and says quickly whether it has one.
