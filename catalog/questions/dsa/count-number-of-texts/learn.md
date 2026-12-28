## Pattern

Count the ways to split a string by its last part, building each count from the counts of shorter beginnings. Multiply the counts of parts that can't affect each other.

## Key insight

Inside one block of a key, sort the messages by their last letter. It takes one, two or three presses, or four on keys 7 and 9. Take it away, and what is left is a message for fewer presses. So each count is the sum of the three or four counts before it. No letter crosses from one key to another, so the counts of the blocks multiply.

## Questions that lead there

1. Show `question`. Which messages could these presses be?
2. Look at the first letter only. How many presses can it take, and what makes it stop?
3. What is left after it, and what question do you ask about that?
4. Write that as a function that calls itself. Show `calls`, then step through it.
5. Which boxes ask the same question? What does that cost on a long string?
6. Take four presses of 4. Show `last-letter`, one group at a time. What is left when you take the last letter away?
7. Why is no message counted twice, and why is none missed?
8. What changes on key 9?
9. The presses change from 4 to 9. Can one letter use both keys? Show `blocks`. So do you add the two counts or multiply them?
10. How many messages are there for no presses at all, and why? Show `boxes`, then step through it.
11. Which boxes does a step never read again? What does that let you keep?

## Traps

- **Three letters on every key.** Ask: "How many letters does key 9 have?" Let them run `nine-fives`.
- **Four presses on a key with three letters.** Ask: "Which letter is four presses of 2?" Let them run `four-twos`.
- **A letter that crosses two keys.** Ask: "Can one letter use a 2 and a 3?" Let them run `all-distinct`.
- **Adding the blocks instead of multiplying.** Ask: "For one choice in the first block, how many can follow?" Let them run `mixed-runs`.
- **Starting the count for no presses at 0.** Ask: "What does every other count add up from?" Let them run `example-1`.
- **Forgetting the remainder.** Ask: "How big is the count for forty presses?" Let them run `long-twos`.

## Prerequisites

- Reading a string one character at a time, and finding where a block of equal characters ends.
- Counting by cases that don't overlap, and adding.
- Multiplying the number of choices when they don't affect each other.
- What a remainder is, and that it can be taken after each addition or multiplication.
