## Pattern

Dynamic programming over one number. The best for each number of presses comes from the best for fewer presses.

## Key insight

Everything ends on one last copy and its pastes, and pasting multiplies whatever the screen held. So the presses before that copy should make as many A's as they can. That is the same question with fewer presses.

## Questions that lead there

1. Show `question`. With 3 presses, can a copy ever help? What does the shortest useful copy cost?
2. You typed an A near the end. What would change if you typed it at the start instead?
3. So what do the last presses of a good answer look like?
4. Say the last copy starts after 3 of 7 presses. How many pastes are left, and how many copies are on the screen at the end?
5. Show `last-copy` and step through it. What gets bigger as the copy moves later, and what gets smaller?
6. Why should the presses before the copy make as many A's as possible? What question is that?
7. Show `repeats` and step through it. Which question is asked twice? What could we keep?
8. Show `boxes` and step through it. Which boxes does each box read, and why are they already final?
9. Why does each box start from the one before it plus one?

## Traps

- **Counting only the pastes.** The text already on the screen is a copy too. Let them run `eight-presses`.
- **Forgetting that select and copy cost two presses.** One copy too many makes 6 presses look better than typing. Let them run `six-presses`.
- **Typing first, then only one copy.** A copy can start after earlier pastes. Let them run `twelve-presses`.
- **Pasting once after every copy.** Doubling again and again wastes presses on select and copy. Let them run `nine-presses`.

## Prerequisites

- Recursion: answering a question with the same question on a smaller number.
- Filling a list from left to right using earlier entries.
