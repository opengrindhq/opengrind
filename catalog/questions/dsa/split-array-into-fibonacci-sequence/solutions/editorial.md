## Try every cut

The digits run together, and nothing shows where one number ends. A number could be one digit long, or ten.

The simplest way is to try every way to cut the string. Each gap between two digits is either cut or left alone. For each way, check three things. Every piece must be allowed, there must be at least three, and each number from the third on must be the sum of the two before it.

The picture below does this for `2468`. Watch how each row fails.

<figure data-figure="every-cut"></figure>

It is correct, because no way to cut is skipped. But n digits have n - 1 gaps, so there are 2ⁿ⁻¹ ways. Checking one takes about n steps, which makes O(2ⁿ × n) time and O(n) space. At 31 digits that is already over a billion ways, and the string can have 200.

## Fix the first two numbers

Most of those ways never had a chance. **Once the first two numbers are chosen, their sum is the third, and every later number follows in the same way.** Call the first two numbers the starting pair.

The picture below starts `36915` with 3 and 6. Watch how the cuts after them are never a choice.

<figure data-figure="next-number"></figure>

So we only search for the starting pair. Try each length for the first number, and each length for the second. Then keep adding, and compare each sum with the next digits. Stop when a sum doesn't fit or no digit is left. The picture below tries every starting pair of `2468`.

<figure data-figure="every-pair"></figure>

Six pairs replace the eight ways to cut. The first pair shows why one matching sum is not enough: 2 + 4 = 6 fits, but 4 + 6 = 10 does not.

This is backtracking, a search that drops a choice as soon as it fails and tries the next. Here only two choices are ever open.

### Leading zeros

A piece longer than one digit can't start with 0. The picture below runs one whole search on `1051520`, where the second number meets that rule. Watch the grid: one leading zero rules out a whole row of pairs.

<figure data-figure="whole-search"></figure>

Without the check, `1001` could be read as 1, 00, 1, and 1 + 0 = 1 seems to hold. The right answer there is an empty list. The first number needs the same check. The sums don't, because a sum is never written with a leading zero.

### The limit

Every number must be below 2^31, and that includes the sums. The string `121474836472147483648` cuts into 1, 2147483647 and 2147483648, and the sum is right. But the last number is exactly 2^31, so the answer is an empty list.

The limit also helps us. 2^31 has ten digits, so no number in the chain is longer than that. In C++ and Java, add in a 64-bit integer, because the sum of two allowed numbers can pass the 32-bit range.

### Why nothing is missed

Any valid chain begins with some starting pair, and the loops try every allowed one. That pair's sums then give exactly the numbers of that chain. In the other direction, we return a list only when every sum fits, no digit is left and there are at least three numbers.

### Cost

The first number has at most 10 lengths, and so does the second. That is at most 100 starting pairs, however long the string is. Checking one pair walks the string once, so the time is O(n). The chain holds at most n numbers, so the space is O(n).
