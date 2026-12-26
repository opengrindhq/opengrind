## Check every number

It is easy to tell whether a number is a palindrome. What's hard is that `n` can be a billion, and palindromes are rare.

The simplest way tests them all. Go from 1 to `n`, compare each number's digits with the same digits reversed, and keep the matches. The list comes out in order for free.

The picture below does this for `n = 121`, with ten numbers in each row. Watch how many green numbers each row gets.

<figure data-figure="every-number"></figure>

That is `n` tests, each reading up to log n digits: O(n log n) time. The list needs O(P) space, where P is the number of palindromes in it. For a billion, the answer holds only about 110,000 numbers, so almost every test is wasted.

## Build only the palindromes

From 10 on, each row had exactly one winner, and the digits the row shares told us which. So we don't need to search for palindromes. We can build them.

The second half of a palindrome is its first half read backwards. Once the number of digits is fixed, the first half is all there is to choose. With an odd number of digits, the first half includes the middle digit, which is not copied.

<figure data-figure="first-half"></figure>

So take the digit lengths from 1 up to the length of `n`. Within a length, count up through the first halves and mirror each one: copy its digits after it in reverse order, leaving out a middle one. When a number passes `n`, stop that length.

<figure data-figure="by-length"></figure>

### Why nothing is missed

- **Every palindrome is built once.** It has one length and one first half, and we visit every such pair in range.
- **The list is already in order.** A longer number is always bigger. Within a length, a bigger first half makes a bigger number, so there is nothing to sort.
- **Stopping is safe.** Once one number passes `n`, every later one of that length is bigger still.

### Details that catch people

- **Odd lengths count too.** Joining a half to its own reverse only makes numbers with an even number of digits. With `n = 101`, that misses 101.
- **Don't copy the middle digit.** The first half 12 makes 121 with three digits, and 1221 only with four.
- **A length may give nothing.** With `n = 100`, the first number of length 3 is 101. It is already past `n`, so we stop at once.
- **Compare numbers, not text.** As text, "99" comes after "100", because 9 is above 1. The picture below takes the same three lengths and compares text, with `n = 100`.

<figure data-figure="text-compare"></figure>

### Cost

We build each of the P palindromes in the answer, plus at most one number that is too big, in the last length. Each takes work for its digits, so this is O(P log n) time. The list takes O(P) space.

For a billion, that is about 110,000 numbers built instead of a billion tested.
