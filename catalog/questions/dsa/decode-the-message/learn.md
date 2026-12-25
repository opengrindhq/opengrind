## Pattern

Read the key once to fill a table, then look up each letter of the message in it.

## Key insight

The first appearance of a letter in the key decides its plain letter, and nothing later changes it. So one read of the key gives all 26 pairs, and the key is never needed again.

## Questions that lead there

1. Show `question`. How would you find what the first letter of this message stands for, using only the key?
2. Suppose you do that again for every letter of the message. What work are you repeating?
3. Show `fill-table` and step through it. Which plain letter does the next new key letter get? What does a space get?
4. Show `repeat`. The table is full and three key letters are left. What should they change?
5. Show `decode` and step through it. What do you do with each letter of the message, and with a space?
6. How many pairs can the table hold at most, and what does that say about the extra space?

## Traps

- **The table turned round.** It goes from plain letter to key letter, so it encodes. The first example passes even with this mistake, since its key is the alphabet backwards. Let them run `direction-trap`, then show the picture of the table turned round.
- **Counting from the last appearance.** The letters are put in order of their last appearance, so a repeat moves a letter to the back. All three examples pass even with this mistake. Let them run `last-seen-trap`, then show the picture of counting from the last appearance.
- **Giving a space a plain letter.** Every letter after it in the key then shifts by one. The second example catches it.

## Prerequisites

- Reading a string one character at a time.
- Storing pairs in a hash map, or in an array with a slot for each character.
