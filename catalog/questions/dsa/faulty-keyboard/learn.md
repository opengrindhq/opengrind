## Pattern

Simulate a list of actions, but don't carry out the costly one. Record it in a flag, and let the flag change how later actions are done.

## Key insight

A reversed screen holds the same letters, read from the other end. So a press doesn't have to move a letter. It only switches which way the stored letters are read, and so which end takes the next letter.

## Questions that lead there

1. Show `question`. Type the first three keys by hand. What is on the screen?
2. What does each kind of key cost if you do exactly what the keyboard does? Show `rewrite`, then step through it.
3. Look at an orange row and the row above it. Are the letters different, or only their order?
4. How could you read the row above to get the orange row without moving a letter?
5. Say the letters stay still. After one press, which end of them is the end of the screen?
6. So where does the next letter go? And after a second press?
7. What is the least you have to remember to know that? Show `two-ends`, then step through it.
8. At each step, read the stored letters in the flag's direction. Do you get the newest screen?
9. The keys run out while the flag is still true. What do you return? Show `last-reversal`, then step through it.
10. A press comes after an earlier press. Which letters does it reverse? Show `newest-only`, then step through it.

## Traps

- **Forgetting the last reversal.** Ask: "The flag is true after the last key. Is the stored order the same as the screen?" Let them run `odd-presses-trap`.
- **Reversing only the newest letters.** Ask: "On the second press, what happens to the letters typed before the first one?" Let them run `two-flips-trap`.
- **Adding the faulty key as a letter.** Ask: "Does an i ever show on the screen?" Let them run `letter-then-faulty`.

## Prerequisites

- Reading a string one character at a time.
- Adding to both ends of a list or a deque.
- A variable that is true or false and is switched as you go.
