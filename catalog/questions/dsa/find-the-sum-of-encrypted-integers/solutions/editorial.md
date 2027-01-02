## Write out every digit

Encrypting a number takes two things: its largest digit, and how many digits it has. A number doesn't hand us either one. We have to look at its digits first.

The simplest way is to turn the number into text, so its digits stand side by side. Read them once to find the largest. Then write that digit once for every digit of the number, turn the new text back into a number, and add it to the total.

The picture below runs this on the first example, `[7, 45, 300]`. Each step replaces one digit. Watch the zeros of 300: they become 3 as well, because every digit is replaced.

<figure data-figure="every-digit"></figure>

This is correct, because it does exactly what the question says. A number here has at most four digits, so each one takes constant work. That is O(n) time for `n` numbers.

Only one short text is kept at a time, so the space is O(1). What we can save is the text itself. Each number is turned into text, written out again and turned back.

## Largest digit times a run of ones

Every digit of an encrypted number is the same. So 55 is 5 × 11, and 333 is 3 × 111. **The encrypted number is the largest digit times a number made only of ones, with a 1 for every digit.**

It works because 111 is 100 + 10 + 1. Multiplying by 3 gives 300 + 30 + 3, which puts a 3 in every place. A single digit times 1 is at most 9, so nothing carries into the next place.

The picture below encrypts each number of the first example with one multiplication.

<figure data-figure="times-ones"></figure>

Both parts come from one pass over the digits, with no text. Dividing by 10 cuts off the last digit: the remainder is that digit, and the quotient is what is left. For each digit, do two things:

- Keep it if it is larger than the largest digit so far.
- Put one more 1 on the end of `ones`, with `ones = ones * 10 + 1`.

When nothing is left, multiply the two. The next picture shows the digits coming off, from right to left. That order doesn't matter, because neither the largest digit nor the count depends on it.

<figure data-figure="one-pass"></figure>

### The trap: adding instead of placing

It is tempting to multiply the largest digit by the number of digits. For 21 that gives 2 × 2 = 4, but the encrypted number is 22. The 2 in the tens place is worth 20, not 2. The picture below shows this mistake on `[21, 34]`, where it returns 12 instead of 66.

<figure data-figure="added-not-placed"></figure>

Also set `largest` and `ones` back to 0 for every number. On `[3, 8, 5]`, a `largest` left over from 8 would turn the 5 into 8.

### Cost

Each number has at most four digits, so the inner loop runs at most four times. That is O(n) time. It stores a few integers and no text, so the space is O(1). With no limit on the size of a number, the time would be the total count of digits, for both approaches.
