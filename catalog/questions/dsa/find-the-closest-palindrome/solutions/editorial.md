## Walk outward from the number

It is easy to tell whether a number is a palindrome. What's hard is knowing which ones are near `n`.

The simplest way is to look around. Check the numbers one away from `n`, then two away, and so on. The first palindrome we meet is the nearest, because every closer number has failed. At each distance we check the smaller number first, so a tie goes to it.

The picture below does this for `n = 1997`.

<figure data-figure="walk"></figure>

Here the answer is only 5 away. But long palindromes are far apart. With 18 digits, the answer can be 550 million away, and every number on the way there is checked and thrown out. If the distance is `D` and `n` has `L` digits, that is O(D × L) time and O(L) space. It is too slow.

## Mirror the left half and add two edge palindromes

A palindrome's right half is its left half read backwards. So we never have to search for one. We pick a left half and copy it across.

This also puts palindromes of one length in order: a larger left half always makes a larger palindrome. Now look at `n = 1997`, whose left half is 19:

- The half 18 makes 1881, which must be below `n`. Any smaller half lands lower still, so it is further away.
- The half 20 makes 2002, which must be above `n`. Any larger half lands higher still.
- The half 19 makes 1991. It starts like `n`, so it can land on either side.

Of all the four-digit palindromes, only these three can win.

A palindrome with a different length can win too. The largest with fewer digits is all nines, here 999. The smallest with more digits is a 1, then zeros, then a 1, here 10001. We call these two the edge palindromes.

That makes five candidates. The picture below builds them, then measures each one's distance from `n`. Watch the row of palindromes in order: everything outside the candidates is crossed out before we measure anything.

<figure data-figure="candidates"></figure>

### When the length changes

The edge palindromes looked useless for 1997. They matter next to a power of ten. The picture below runs the same steps on `n = 1000`. Lowering its left half, 10, leaves 9, which has lost a digit.

<figure data-figure="power-of-ten"></figure>

The same thing happens at the other end. For `n = 99`, raising the left half from 9 gives 10, which has gained a digit. The answer there is the longer edge palindrome, 101.

### Details that catch people

- **`n` can be a palindrome.** Then the middle candidate is `n` itself, at distance 0, and we skip it. For `1991` that leaves 1881 and 2002 on its two sides, and 2002 wins.
- **An odd length has a middle digit.** It belongs to the left half but isn't copied. The half 123 makes 12321, not 123321.
- **Large numbers.** The answer can be 10^18 + 1, which needs a 64-bit integer. In JavaScript, use `BigInt`.

### Cost

There are at most five candidates, however long `n` is. Building and measuring one takes work for each digit, so this is O(L) time. The candidates are stored as text, so it is O(L) space.
