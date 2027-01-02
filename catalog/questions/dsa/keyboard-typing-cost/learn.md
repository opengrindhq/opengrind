## Pattern

Note where everything is once, then make one pass that looks up each position and adds the cost of the slide from the last one.

## Key insight

The keys never move, so each letter has one fixed position. Noted once, it turns every search into one lookup, and the cost of a letter is the difference between two positions.

## Questions that lead there

1. Show `question`. Where is the finger before anything is typed, and which key does it need first?
2. What does that first slide cost, and how did you find the number?
3. How would you find the position of every letter with no cleverness at all? Show `search-each-time`, then step through it.
4. From the second letter on, how many of the keys read were new?
5. What about the keyboard stays the same for the whole message? What could you write down before typing?
6. With the positions written down, which two numbers give the cost of one slide?
7. What must you remember from one letter to the next?
8. Show `walk`, then step through it. Why is a slide to the left added and not taken off?
9. What does a letter cost when it is the same as the one before it?
10. What if the finger began on the first letter? Show `first-slide-missing`, then step through it.

## Traps

- **Losing the first slide.** Ask: "Where is the finger before the first letter?" Let them run `one-letter-far`.
- **Forgetting the absolute value.** Ask: "What does your sum do when the finger slides left?" Let them run `example-1`.
- **Never moving the finger.** Ask: "After typing the first q, where does the next slide start?" Let them run `repeated-q`.
- **Measuring from the letter's place in the message.** Ask: "Is that number a position on the keyboard?" Let them run `example-1`.

## Prerequisites

- A single pass over a string.
- A hash map, or an array with one place for each letter.
- Absolute value as a distance on a line.
