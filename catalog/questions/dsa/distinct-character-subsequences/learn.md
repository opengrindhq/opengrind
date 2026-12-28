## Pattern

Backtracking over positions: grow a string one later letter at a time, and skip a letter the string already holds.

## Key insight

Once a string repeats a letter, adding more letters can't undo it. So the whole branch below that choice can be cut. A letter counts as used only while it is in the string.

## Questions that lead there

1. Show `question`. Why are there two rows that read `ek`?
2. How would you list every subsequence if repeated letters were allowed? How many are there for fifteen letters?
3. Suppose all fifteen letters are the same. How many of those strings would you keep?
4. Your string is `e`, and the next letter is another `e`. Could any later letter make that string valid again?
5. So what can you skip besides `ee` itself?
6. Show `grow`, and step to the first crossed-out box. Which box below it is crossed out too, and why?
7. Step once more, then again. The second `e` is taken this time. What changed?
8. What does your code need to remember to tell those two moments apart?
9. What goes wrong if the letter is never released? Show `never-released`, then step through it.

## Traps

- **Never releasing a letter.** Ask what is in the string after stepping back, and what the set says. Let them run `example-4`.
- **Dropping answers that read the same.** Ask which positions each one keeps. Let them run `aab-repeat`.
- **Checking only the letter just before.** A repeat can have another letter in between. Let them run `abab`.
- **Recording only finished strings.** A string is an answer as soon as it is built, not only when the letters run out. Let them run `example-1`.
- **Starting each search from the beginning again.** Then letters come out in the wrong order. Let them run `example-2`.

## Prerequisites

- Recursion that adds a letter, calls itself, then takes the letter back out.
- A set, or an array of 26 flags, to ask whether a letter is present.
- A subsequence as a choice of positions, kept in order.
