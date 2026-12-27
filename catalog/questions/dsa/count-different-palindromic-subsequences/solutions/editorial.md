## Collect every palindrome

The same palindrome can be made in many ways. From `dcd` you can keep the first d or the last one, and both give `d`. It must count once.

The simplest way is to try everything. Each letter is kept or deleted, and the letters kept, in order, are one choice. If a choice reads the same backwards, put it in a set, a collection that holds each item once. The answer is the size of the set.

The picture below runs this on `dcd`. Watch the second d: it is a palindrome, but the set already has it.

<figure data-figure="every-choice"></figure>

This is correct, because no choice is skipped. But each extra letter doubles the choices, so `n` letters give 2^n of them. Each takes `n` steps to build and reverse. The time is O(2^n · n), which never finishes for 1,000 letters. The set can hold about that much too, so the space is O(2^n · n).

## Count inside every stretch

We need to count palindromes without making them, and still count each one once.

Sort them by their end letter. For the letter `a` there are three kinds:

- `a` alone.
- The pair `aa`.
- A pair of a's around a shorter palindrome, such as `aba`.

The shorter palindrome comes from the letters between the two a's. That is the same question on a shorter stretch of the string.

But which two a's? The string `aaba` has three, so it has three pairs. The picture below tries each one. Compare what the pairs make.

<figure data-figure="widest-pair"></figure>

The first and last `a` have the most letters between them. Any palindrome another pair can make, this pair makes too. So use only this pair, and nothing is counted twice.

Now find the count for every stretch, and write each one in a table. The cell in row `i` and column `j` is the stretch from place `i` to place `j`. For each letter in the stretch:

- Add 1 for the letter alone.
- If it appears at least twice, add 1 for the pair.
- Then add the cell for the letters between its first and last place. Each palindrome there gives one longer palindrome.

That cell starts further down and ends further left. So we fill the bottom row first, and each row from left to right.

The picture below fills the table for `aaba`. Watch the orange cell: it is the count the pair of a's goes around.

<figure data-figure="stretches"></figure>

The top right cell is the whole string, so it is the answer. Filling a table for every stretch like this is called interval dynamic programming.

To find a letter's first and last place in a stretch without searching, we prepare two lists per letter. `first` holds the next place of the letter at or after each position. `last` holds the latest place at or before it.

### Why nothing is counted twice

Palindromes with different end letters are different, so the letters' counts can be added. For one letter, the three kinds have length 1, length 2, and 3 or more. Two longer ones are equal only if their middles are equal, and the cell between counts each middle once.

### The traps

Using every pair of a letter counts repeats. On `aaa` it returns 5, but the answer is 3: `a`, `aa` and `aaa`.

The pair need not sit at the ends of the stretch. In `abab`, the last a is at place 2, before the final b. Using a pair only when it fills the whole stretch returns 2 there. The answer is 6.

### The cost

There are about n²/2 stretches, and each looks at four letters. The time is O(n²). The table has one cell per pair of places, so the space is O(n²). Every cell is stored modulo 10^9 + 7, since the counts grow far past what an integer holds.
