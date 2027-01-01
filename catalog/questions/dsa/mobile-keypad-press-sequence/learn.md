## Pattern

Lookup table: when the same small set of inputs keeps coming back, work out every answer once and read it after that.

## Key insight

A letter's presses depend only on its key and its place on that key, never on the word. So 26 answers, worked out once, type any word.

## Questions that lead there

1. Show `question`. How would you type the `z` on this phone? Which key, and how many presses?
2. What two things do you need to know about a letter to type it?
3. Say the keys are written in code as a list of eight strings. How would you find those two things for one letter? Show `search`, then step through it.
4. The code finds `a` at place 0 on its key. How many presses is that?
5. At the second `o`, what work is done again?
6. Does the answer for `o` ever change from one word to another?
7. So what could you work out before you read the word? Show `fill`, then step through it.
8. What is different about key 7? Which other key is like it?
9. With the table full, what is left to do for each letter? Show `read`, then step through it.
10. How does the time grow with the word? What about the table's size?

## Traps

- **Three letters on every key.** Keys 7 and 9 hold four. Ask: "How many letters are on key 7?" Let them run `four-letter-key`.
- **Pressing zero times.** Places in code start at 0, but the first letter takes one press. Let them run `single-a`, where the answer comes out empty.
- **Taking the key's position in the list as its digit.** The first key in the list is key 2, so the digit is the position plus 2. Let them run `single-a` here too.
- **Putting a gap between letters.** The digits are joined with nothing between them. Let them run `example-1`.

## Prerequisites

- Loops over a string and over a list.
- Repeating a character and joining strings.
- A map, or an array with one slot for each letter.
