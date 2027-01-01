## Pattern

Fix the start, group the ends by their number of zeros, and count each group with one subtraction.

## Key insight

While the number of zeros stays the same, a longer substring only gains ones. So the ends that work in a group are one unbroken run up to the next zero. And `z` zeros need `z × z` ones, so only about √n values of `z` can ever fit.

## Questions that lead there

1. Show `question`. How many ones does a substring with two zeros need? And with none?
2. How would you count them with no cleverness at all? Show `every-substring`, then step through it.
3. Start at position 0 of `100111`. `100` fails. Can a longer one from the same start still work?
4. So we can't stop at the first failure. How many substrings would that leave us to check for 40,000 characters?
5. Keep the start, and look only at the ends that give exactly one zero. Where does that group begin and end?
6. Inside the group, what is every added character? So once one end works, what about the later ones?
7. With `z` zeros, what is the shortest length that can work?
8. Which two things decide the first end that works? Show `by-zero-count`, and step through the first start.
9. Why does the second start stop before it reads the rest of its row?
10. How large can `z` get for a string of `n` characters? What does that make the cost?

## Traps

- **Asking for more ones than the square.** Ask whether an exact match counts. Let them run `one-zero-one-one`.
- **Forgetting the substrings with no zeros.** Let them run `two-ones`.
- **Stopping at the first failure.** Ask what more ones could do to a failing substring. Let them run `example-4`.
- **Adding a negative count.** When the next zero comes too soon, the subtraction drops below zero. Let them run `all-zeros`.
- **Trying every zero after the start.** The answer is right, but there can be 40,000 of them. Ask when the shortest length stops fitting.

## Prerequisites

- Counting substrings by their start and end.
- Keeping a list of the positions of one character.
