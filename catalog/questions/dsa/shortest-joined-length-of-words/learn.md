## Pattern

Dynamic programming where the state is the pair of letters at the two ends of the string.

## Key insight

A new word only touches an end of the string. So two strings with the same first letter and the same last letter are changed alike by every later word, and only the shorter one is worth keeping.

## Questions that lead there

1. Show `question`. When does a join lose a letter, and how many can it lose?
2. What would you try first, if you could keep only one string? Show `one-string`, then step through it.
3. Both joins had the same length. What made one of them better later?
4. So keep both. How many strings is that after 1,000 words? Show `every-string`, then step through it.
5. Look at the orange and the blue string. What do they have in common?
6. Can any later word help the orange one catch up?
7. So what is all you need to remember about a string?
8. How many different pairs of end letters are there?
9. The word goes on the right. Which end letter stays, and which one changes? And on the left?
10. Two strings land on the same pair. What do you do? Show `best-ends`, then step through it.
11. After the last word, where is the answer?

## Traps

- **Keeping one string and taking the shorter join.** Ask what each string would do with the next word. Let them run `tie-in-the-middle`.
- **Only ever putting the word on the right.** Ask what else the rule allows. Let them run `rotated-triple`.
- **Comparing the wrong letters on the left.** The word's last letter touches the string's first. Let them run `example-3`.
- **Overwriting a box without comparing.** A longer string can land there after a shorter one. Let them run `mixed-rotations`.
- **Filling the same boxes they read from.** A string can then skip a word. Let them run `example-1`.
- **Starting empty boxes at zero.** A pair that no string has then looks free. Let them run `no-shared-ends`.
- **Removing a longer overlap.** A join drops one letter at most. Let them run `triple-repeat`.

## Prerequisites

- Reading the first and last letter of a string.
- A map or a grid that keeps the smallest value seen for each key.
