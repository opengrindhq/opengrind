## Pattern

Work out each position's total from the end, with one running sum that you update as you go.

## Key insight

Each operation moves a prefix. A letter is therefore moved by every operation at or after its own position, and none before. Summing from the end gives every letter its full total in one pass.

## Questions that lead there

1. Write the literal version out loud. How many letter moves is that for 100,000 letters?
2. Pick one letter in the middle. Which operations move it?
3. Does an operation at a later index move that letter? Does one at an earlier index?
4. So for a fixed letter, which shifts count, and in what direction do you need to add them?
5. If you go through the letters in that direction, what can you keep from one letter to the next?

## Traps

- **Adding from the front.** Ask which operations touch the first letter, and which touch the last. Let them run `prefix-trap`.
- **Moving only one letter.** Ask whether an operation at index 1 touches the letter at index 0. Let them run `single-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Modular arithmetic, and why adding 26 steps changes nothing.
- Prefix and suffix totals as a general idea.
