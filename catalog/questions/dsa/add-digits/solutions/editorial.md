## Repeat the rounds

The rule is easy to follow. What's hard to see is where it ends up, because each round gives a new number with new digits.

So start by doing what the question says. Take the last digit off the number, add it to a total, and go on until no digit is left. That is one round. If the total has more than one digit, it is the next number.

The picture below does this for the first example, one digit at a step. Watch the total at the end of each row become the number that starts the next row.

<figure data-figure="by-hand"></figure>

One round is not always enough. On `num = 88` it gives 16, but the answer is 7. And 10 still has two digits, so it needs a round too.

### Cost

A round looks at every digit once, and a number `num` has about log `num` digits. Later rounds work on a much shorter number. So this is O(log num) time and O(1) space.

Here that is very little work. The largest inputs have ten digits, and no input needs more than three rounds. Ten digits add up to at most 82, and 82 or less adds up to at most 16. That makes 14 digits to add at most. This solution is correct and fast enough.

## Skip the rounds

Can we know the answer without any round? For that, look at what a round takes away from the number.

A 9 in the tens place is worth 90, but the total counts it as 9. The picture below works out what each digit of the first example loses this way.

<figure data-figure="what-a-round-loses"></figure>

**A round only ever takes away nines.** So write the numbers from 1 in rows of nine. One row up is nine less, in the same column, so a round can only move straight up. Watch the column in the picture below.

<figure data-figure="same-column"></figure>

The rounds stop in the top row, because its numbers have one digit. So the answer is the top number of the column that `num` starts in, and we can work out that column directly.

Number the columns from 0. The column is then the remainder of `num - 1` divided by 9, and its top number is one more.

<figure data-figure="read-column"></figure>

The answer is `1 + (num - 1) % 9`. This single digit is known as the digital root of the number.

### The two traps

Returning `num % 9` looks simpler, but it gives 0 for a multiple of 9. The picture below shows why the answer there is 9, and why 0 is on its own.

<figure data-figure="last-column"></figure>

So the code returns 0 for `num = 0` before anything else. In Python, the formula would give 9 there, because `(0 - 1) % 9` is 8. In C++, Java and JavaScript that remainder is -1, so the formula happens to give 0. The check makes the rule plain in every language.

### Why it's correct

Every round leaves the number in its column, and a positive number never becomes 0. Each round also makes the number smaller while it has two digits or more. So the rounds must end at the top number of that column.

### Cost

This takes one subtraction, one remainder and one addition, whatever the size of `num`. That is O(1) time and O(1) space. The first solution adds 14 digits at most, so you won't notice the difference in speed. What we gain is code with no loop, and a reason for the answer.
