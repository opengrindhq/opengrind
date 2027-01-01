## Count along the alphabet

Every character stands alone: what it becomes never depends on its neighbours. So we can go through the string once and write one piece for each character. A digit is its own piece. The only work is finding a letter's position.

The simplest way is to count. Start at `A`, go along the alphabet, and stop at the letter you want. The number of letters counted, with that letter included, is its position.

The picture below does this for `Cc7aZ`. Watch how much of the alphabet turns blue for each letter.

<figure data-figure="count"></figure>

It is correct, and it is fast enough here. But it does the same counting again and again. The four letters of this small string took 3 + 3 + 1 + 26 = 33 steps. A string of 100,000 letters `Z` takes 2.6 million.

### Cost

Each letter costs at most 26 steps, so the time is O(26 × n) for `n` characters. The pieces take O(n) space.

## Map each character

We can get a letter's position with no counting. A computer stores each character as a number, called its character code. The codes of `A` to `Z` follow each other: `A` is 65, `B` is 66, up to `Z` at 90. So a letter's code minus the code of `A` is the number of letters after `A`.

That number is 0 for `A` itself, but positions start at 1. So we add 1.

In the picture below, the alphabet carries its codes. Each step looks at one letter and does one subtraction.

<figure data-figure="subtract"></figure>

You don't have to remember 65. Every language can give you the code of `A`.

### Why it is correct

The codes go up by one from each letter to the next, with no gaps. So the subtraction counts exactly the letters we would have passed. Making every letter a capital first means one sum works for both kinds.

### Three mistakes

**Forgetting to add 1.** Then `a` gives `0`, and every letter is one too low.

**Skipping the capital step.** Small letters have their own codes, starting at 97. So `a` would give 97 − 65 + 1 = 33. You could also keep small letters and subtract the code of small `a`.

**Sending a digit through the sum.** The digit `9` has code 57, so it would give 57 − 65 + 1 = −7. Check for a digit first, and copy it.

### Joining the pieces

Collect the pieces and join them once at the end, or use a string builder. In some languages, adding to a string copies everything written so far. Doing that for every character can make the total work quadratic.

### Cost

Each character takes constant work, so the time is O(n). Each piece is at most two characters long, so the answer and its pieces take O(n) space.
