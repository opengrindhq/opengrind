## Move on from the letter before each digit

A digit means nothing on its own here. The `1` in `a1` becomes `b`, and the `1` in `y1` becomes `z`. So each digit has to be worked out with the letter just before it.

### The simple way

Find the first digit, work out its letter, and build a new string with that letter instead of the digit. Then do the same for the next digit, until none are left.

This is correct, but it copies the whole string once for every digit. For 100 characters that is 50 copies of 100 characters, or 5,000 characters written. In general it takes O(n²) time. A string this short won't notice, but the copying is easy to avoid.

### Write into one list

We only ever need one copy. Put the characters in a list, `chars`, and write each new letter over its digit. Digits sit at indices 1, 3, 5 and so on, so `i` can start at 1 and move two indices at a time.

The picture below runs this on `q5r0`. Watch the blue letter and the digit beside it: nothing else in the string matters.

<figure data-figure="one-pair"></figure>

The code doesn't count one place at a time. Characters are stored as numbers, and the letters from `a` to `z` have numbers in a row. So `q` plus 5 is `v`. The statement promises that no result goes past `z`.

### Why one pass is enough

Could an early change spoil a later one? **We only write where digits were, and we only take our start from letters.** So the letter before a digit is always the one from `s`. The picture below shows it on `b0y1z`: every arrow starts at a letter of `s`.

<figure data-figure="only-letters"></figure>

This string also ends in a letter with no digit after it. The loop never needs to look past the end, because it visits only the digits.

### Mistakes to avoid

**Replacing every copy of a digit.** In Python, `s.replace("1", "b")` changes every `1` at once. The picture below runs that on `a1b1`.

<figure data-figure="every-copy"></figure>

Two equal digits can follow different letters. So replace only the digit at `i`.

**Adding the digit's character instead of its value.** The character `0` is stored as the number 48. On `m0`, adding 48 goes far past `z`. Turn the digit into its value first: 0 for `0`, 1 for `1`, and so on.

### Cost

Each digit takes one read of a letter, one addition and one write. That is O(n) time for `n` characters. The list and the answer hold `n` characters each, so it is O(n) space.
