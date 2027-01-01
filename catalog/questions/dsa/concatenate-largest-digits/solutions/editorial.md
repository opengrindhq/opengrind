## Read each number as text

We need the largest digit of a number, but an integer doesn't hand over its digits one by one.

Text does. Write the number as text, and every digit is a character. The characters `0` to `9` compare in the same order as the digits. So walk the characters, keep the position of the largest, and add that character to the answer.

The picture below runs the first example. Each step handles one number. Watch the answer grow by one character.

<figure data-figure="largest-character"></figure>

Each number adds exactly one character, in the order a, b, c. That is the answer as text, so turn it into a number at the end.

Let `d` be the number of digits in all three numbers together. Each is looked at once, so this takes O(d) time. The three texts take O(d) space. That is correct and fast. But we build text only to read digits, and arithmetic can do that without it.

## Scan each number's digits

The largest digit is the same whichever end we start from. So we can start from the right, where arithmetic reaches a digit easily:

- `x % 10` is the last digit of `x`.
- Dividing `x` by 10 and dropping the remainder removes that digit.

Keep the largest digit seen so far, and repeat until `x` is 0. The picture below does this for the first example. Watch the 8 in 908: it is the largest so far, until the 9 is read.

<figure data-figure="peel-digits"></figure>

Now join the three digits. Multiplying a digit by 100 puts it in the hundreds, and multiplying by 10 puts it in the tens. The third digit stays in the units.

<figure data-figure="join-places"></figure>

### Why it is correct

Each pass removes one digit, and only after comparing it. The loop ends when `x` is 0, so no digit is left unread. Every number is at least 1, so its largest digit is at least 1 and replaces the starting 0. The answer then always has three digits.

### Two ways to get it wrong

The first is a loop that stops too soon. With `while x > 10`, the first digit of a number is never read. The picture below runs that version on 190, 21 and 3.

<figure data-figure="stop-too-soon"></figure>

`while x > 9` has the same problem: it stops when one digit is left. The loop must run while `x > 0`.

The second is keeping one largest digit for all three numbers. On the first example, the 9 from 908 stays for 77, and the result is 499 instead of 497. Start again from 0 for each number.

### Cost

Each digit is read once, so this takes O(d) time. A number here has at most seven digits, so that is at most 21 passes. Only a few integers are stored, so it takes O(1) space.
