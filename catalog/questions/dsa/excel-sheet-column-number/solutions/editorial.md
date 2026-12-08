## Weight each letter by its place

Look at each letter and count how many places it sits from the right. The last letter is in place 0, the one before it is in place 1, and so on. A letter's value is its position in the alphabet, from 1 for A to 26 for Z. Multiply that value by 26 raised to its place, and add up the results.

This is correct. It is also slower than it needs to be, because each power of 26 is worked out again for every letter. With names of at most seven letters, the cost is trivial, but the method does more work than the next one.

## Grow one total, letter by letter

Start with a total of zero. Go through the letters from left to right. For each one, multiply the total by 26 and add the letter's value. Multiplying by 26 shifts everything already counted one place to the left, which is exactly what the next letter needs.

Each letter is handled once, so the time is O(n) for a name of n letters, and the extra space is one number.

## Walkthrough on example 1

Take the name `AZ`. A is 1 and Z is 26.

- Start with a total of 0.
- The letter A: 0 × 26 + 1 = 1.
- The letter Z: 1 × 26 + 26 = 52.

The answer is 52. Example 2, `BA`, works the same way: 0 × 26 + 2 = 2, then 2 × 26 + 1 = 53.
