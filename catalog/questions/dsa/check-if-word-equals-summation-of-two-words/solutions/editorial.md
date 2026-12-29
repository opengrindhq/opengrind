## Weigh each letter by its place

One letter is easy: `c` is 2. But a word is not just the sum of its letters. In `cb` the c stands for 20, because the word reads as 21.

Try adding the values anyway. `ba` gives 1 + 0 = 1, and `ab` gives 0 + 1 = 1. The two words look equal, but their numbers are 10 and 1. The order has to count.

Ordinary numbers already handle this. The last digit counts ones, the one before it tens, then hundreds. So count the letters to a letter's right, and multiply by ten once for each. That is what the letter's place is worth. Multiply its value by that, and add up the word.

The picture below does this for `cb`, `bad` and `bce`. Watch the `a` in `bad`. It adds 0, but it pushes the `b` up to the hundreds.

<figure data-figure="by-place"></figure>

### Cost

Say the words have `L` letters in total, and the longest has `k`. The worth of a place is worked out again for every letter, with up to `k - 1` multiplications. That is O(L × k) time and O(1) space. With eight letters it is quick, but the work repeats. The worth of the hundreds place is ten times the tens place, and we never use that.

## Turn each word into its number, then add

Read a word from left to right and keep the number it makes so far. After `b` and `a` the number is 10. What does one more letter do to it?

Every digit already there gets one more letter on its right. So each moves one place left and is worth ten times more. The last place is now free for the new letter. The picture below shows it for the `d` in `bad`.

<figure data-figure="next-letter"></figure>

**So one step adds a letter: multiply the number by 10, then add the letter's value.** We no longer need to know how long the word is or what any place is worth.

Start each word at 0 and take its letters in order. When all three numbers are ready, add the first two and compare the sum with the third. The picture below runs this on the same three words. Each new number becomes the start of the next column.

<figure data-figure="grow"></figure>

### Why it's correct

After each letter, the number is exactly what the letters so far spell. That holds for the first letter, since 0 × 10 adds nothing. Each later step keeps it true, because the old digits move left and the new one takes the last place. So after the last letter we have the whole word's number.

An `a` at the front keeps the number at 0, so `aab` comes out as 1 with no special case.

Reading each word from the wrong end is a slip that some tests miss. On `cb`, `bad` and `bce` it gives 12 + 301 = 313 against 421, so it returns false. The answer is true.

### Cost

Each letter takes one multiplication and one addition, so the time is O(L). We keep three numbers and a few variables, which is O(1) space. A word has at most eight letters, so the largest sum is 99,999,999 + 99,999,999 = 199,999,998. That fits in a 32-bit integer.
