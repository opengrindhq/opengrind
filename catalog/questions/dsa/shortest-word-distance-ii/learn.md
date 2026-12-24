## Pattern

Do the reading once, when the object is made. Then answer each question with two pointers over two lists that are already in order.

## Key insight

Once two places are measured, the earlier one is finished. Every later place of the other word is farther from it, so it can be dropped with all the pairs it still had.

## Questions that lead there

1. Show `question`. What does the object get once, and what does it get again and again?
2. How would you answer just one question? Show `rescan`, then step through it.
3. When you reach a ham, which tea behind it is the nearest?
4. How many reads is that for 5,000 questions on 30,000 words? Which of them tell you something new?
5. What could you write down once, so that no question reads the list again? Show `build`, then step through it.
6. Why is each word's row in order, though nobody sorted it?
7. Now you have the places of tea and the places of ham. Must you measure every pair? Show `walk` at its start.
8. The first tea is at 0 and the first ham is at 4. Could a later ham be closer to that tea? So what can you drop?
9. Step through `walk`. At each step, say which place goes before you move.
10. One of the rows has run out. Why can you stop?
11. What does a second question cost? Show `reuse`, then step through it.

## Traps

- **Moving on from the later place.** Ask: "Which of the two places can still find a closer partner?" Let them run `first-occurrence-trap`.
- **Comparing only the first places.** Ask whether a later place could be closer. Let them run `repeats-of-three`.
- **Looking only forward.** Ask: "Can the second word come before the first one?" Let them run `forward-only-trap`.
- **Forgetting that a gap has no sign.** Ask what the subtraction gives when the second word comes first. Let them run `two-words`.

## Prerequisites

- Lists, and hash maps from a key to a list.
- Walking through two lists with an index in each.
