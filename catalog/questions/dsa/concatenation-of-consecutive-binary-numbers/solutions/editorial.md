## Join the binary strings

The task tells us what to do, so do exactly that. Write each number from 1 to `n` in binary, and call each one a piece. Join the pieces in order. Read the whole string as one binary number, and take the remainder.

<figure data-figure="join"></figure>

This is correct, because it follows the statement word for word. The trouble is size. For `n = 100,000` the string has 1,568,946 digits, and we store every one to return a single small number.

There are `n` pieces of at most `log n` digits each, so the time and the space are O(n log n). Python's integers can hold the whole value. The code in the other languages reads the string digit by digit and keeps only the remainder.

## Make room, then add

We don't need the string. We only need what it spells, and **we can work out that value again each time a piece arrives**.

Say the string so far spells 6, which is `110`. The next piece is 3, or `11`. Its **width**, the number of binary digits it takes, is 2.

Writing `11` on the end pushes the old digits 2 places left. Each place doubles them, so 6 becomes 24. The 2 emptied places hold zeros, so adding 3 just fills them in: 27.

In code, moving a number's binary digits left is called a left shift: `result << width`. JavaScript multiplies by a power of two instead, because its shift cuts numbers to 32 bits.

In the picture below, each row is the running value after one more number. Watch the blue piece turn orange and move left when the next piece needs room.

<figure data-figure="grow"></figure>

### Why the remainder can be taken early

The running value still grows as long as the string. So after every piece we keep only its remainder modulo `10^9 + 7`.

That is safe. Taking the remainder removes whole copies of `10^9 + 7`. A later move multiplies those copies by a power of two, and they would still have been whole copies. The final remainder drops them anyway.

<figure data-figure="early"></figure>

### Why it works

After each number, the running value is what the string so far spells, up to whole copies of `10^9 + 7`. It holds at the start, where an empty string gives 0. Each step keeps it true. After `n`, it is the answer.

### Where near misses go wrong

The first trap is using the width of `n` for every piece. On `n = 4` that puts extra zeros between the pieces, and returns 668 where the answer is 220.

<figure data-figure="one-width"></figure>

The second trap is a 32-bit running value with one remainder at the end. The string for `n = 11` has 33 digits, so its first digit is lost. Even with a remainder every time, 32 bits are too few. The moved value can reach almost `10^9 + 7` times 2 to the power 17, so use a 64-bit integer.

### Cost

Each number takes one move, one addition and one remainder. A width is at most 17 here, so finding it counts as constant work. The time is O(n). We keep only the running value, so the space is O(1).
