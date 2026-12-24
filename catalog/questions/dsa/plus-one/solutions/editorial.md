## Join the digits into a number

Adding one to a number is easy. The hard part is that the number comes as a list, and it can have 100 digits.

The direct way is to build the number, add one, and split it back into digits. `[6, 9, 9]` becomes 699, then 700, then `[7, 0, 0]`.

This is correct only if the number type can hold 100 digits. A 64-bit integer overflows at 19 or 20 digits. Python integers have no size limit. Java has `BigInteger` and JavaScript has `BigInt`. C++ has nothing built in, so the code there keeps the number in 32-bit parts.

It also does more work than the task needs. Turning n digits into a number and back takes O(n²) time in these versions, since each digit can touch the whole number so far. The number itself takes O(n) space. Yet one more than 2507 differs in only one digit. We can change the list directly.

## Add one from the right and carry left

Do it as you would on paper. Start at the last digit, where the ones are.

If that digit is below 9, add one to it. The result still fits in one place, so nothing else changes and we stop.

If the digit is 9, it becomes 10, which doesn't fit in one place. Ten ones are worth one ten. So write 0 and add one to the digit on the left. That one is called the carry.

Now the next digit has the same question to answer: can it take one more? So the same rule runs again, one place to the left.

The picture below adds one to 699. Watch the arrow: it passes the one along until a digit has room for it.

<figure data-figure="walk"></figure>

Only the nines at the right end turn into zeros. The first digit below 9 takes the one and ends the walk. Every digit to the left of it stays the same.

### When every digit is 9

What if no digit has room? Then the walk goes past the first digit with a one still to place. It needs a new place at the front, so the answer is one digit longer.

<figure data-figure="new-place"></figure>

This is the only case where the list grows. The code reaches the line after the loop only when every digit was 9. By then they are all zeros, so it puts a 1 in front.

### Why it is right

Turning a 9 into 0 takes away nine in that place. Adding one to the next place gives back ten. Together they add exactly one, which is what was asked. When a digit below 9 takes the one, nothing is left to add.

### The traps

- **Leaving out the new first digit.** The test `all-nines` catches it: 999 would become `[0, 0, 0]`.
- **Passing the one along only once.** On `carry-chain`, `[1, 9, 9]`, the middle digit would become 10. A digit can never be 10, so the walk must go on.

### The cost

The walk visits each digit at most once, so the time is O(n). It often stops at the last digit, but a list of nines makes it visit them all.

The code copies the list and leaves the input alone, so the space is O(n). If you may change the input, you can write into it. Then only the all-nines case needs a new, longer list.
