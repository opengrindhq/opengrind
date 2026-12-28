## Pattern

One-dimensional dynamic programming over end positions. Keep the sum for all substrings that end here, and update it from the sum one letter earlier.

## Key insight

Adding a letter raises a substring's appeal by one only if the substring didn't hold that letter yet. Those are the substrings that start after the letter's last copy. Their number is one subtraction, so nobody has to list them.

## Questions that lead there

1. Show `question`. Which different letters are in the marked substring?
2. How would you get the answer with no cleverness at all? Show `every-substring`, then step through it.
3. When you take in one more letter, what are the only two things that can happen to the appeal?
4. How many substrings do 100,000 letters have?
5. Show `one-more-letter`, up to the substrings that end one place earlier. Add the next letter to each one. Which appeals go up?
6. Show the last copy. What do the starts that gain have in common? Then show the gain.
7. How do you count those starts without looking at each one?
8. What if the letter has never appeared before? Which position should stand for its last copy?
9. So what must you remember from one letter to the next? Show `one-pass`, then step through it.

## Traps

- **Using 0 for a letter not seen yet.** Ask how many starts the very first letter has. Let them run `one-letter`.
- **Keeping a letter's first copy, not its last.** Ask which earlier copy decides whether a substring already holds the letter. Let them run `one-letter-repeated`.
- **Adding only the gain to the total.** Ask what happened to the appeals the longer substrings already had. Let them run `two-different`.
- **Counting equal substrings once.** Ask whether the two single letters sit at the same place. Let them run `two-same`.
- **Keeping the total in 32 bits.** In C++ or Java, ask how big the total can get. Let them run `all-z`.

## Prerequisites

- What a substring is, and why there are about n²/2 of them.
- Keeping a sum up to date in one pass.
- A set, or an array with one entry per letter.
