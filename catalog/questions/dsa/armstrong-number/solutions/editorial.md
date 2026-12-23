## Count the digits, then add each digit's power

The rule is short, but one part of it moves: the exponent. 370 has three digits, so each is raised to the power 3. 1634 has four, so each is raised to the power 4. The number itself decides.

So count first. We can't work out the power of even the first digit until we know how many digits there are. Turning the number into text gives us both: its length is the count `k`, and its characters are the digits.

Raising a digit to the power `k` means multiplying `k` copies of it. The picture below does this for 1634. Watch the shape of the grid: a row for each digit, and as many copies in each row as there are rows. Each row's product goes into the total.

<figure data-figure="four-digits"></figure>

The powers are 1, 1296, 81 and 256, and they add up to 1634. The total equals the number, so the answer is true.

A shorter number gets a smaller exponent. The second example, 58, has two digits, so they are squared. The total is 89, not 58, and the answer is false.

<figure data-figure="two-digits"></figure>

### Why it's correct

The code does what the definition says. Every digit is added once for each place it appears in, with the same exponent. Then one comparison decides. We compare only at the end, when every digit is in.

A single digit is raised to the power 1, which leaves it unchanged. So every number from 1 to 9 is an Armstrong number.

### The mistakes to avoid

**Always cubing.** The best-known examples have three digits, so it is tempting to write 3 as the exponent. The picture below runs that code on 1634. Each digit is one copy short, and the total stops at 308.

<figure data-figure="always-three"></figure>

It fails on `num = 9` too: 9 cubed is 729, but the answer is true.

**Losing the leading digit.** You can also split the number with arithmetic: take the remainder by 10 as the next digit, then divide by 10. That loop must run until nothing is left. If it stops while one digit remains, 1634 gives 1633. This loop also uses up `num`, so keep a copy to compare with.

**Keeping the total in too small a type.** For 999999999, the total is nine times 9 to the power 9, about 3.5 billion. A signed 32-bit integer stops near 2.1 billion. Use a 64-bit total in C++ and Java.

### Cost

Let `d` be the number of digits. Each of the `d` digits takes at most `d` multiplications, one for each cell of the grid's copies. That is O(d²) time. The text holds `d` characters, so it is O(d) space. Here `d` is at most 10, so both are tiny.
