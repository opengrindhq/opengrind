## Find the last digit first

The gaps are uneven. Most rows of ten lose one number, but the nineties lose all ten, and 900 to 999 lose a hundred. So you can't add a fixed amount to `n`.

The simplest way is to count. Go up from 1, skip every number that contains a 9, and stop at the `n`-th one left. That is correct, but position 100,000 means checking 162,151 numbers. We want one step for each digit.

### Every row keeps nine

Put 0 in front of the list, at position 0. Every other number keeps its position. Now write the numbers in rows of ten and cross out the ones with a 9.

<figure data-figure="nine-to-a-row"></figure>

**Each row left keeps exactly nine numbers, ending in 0 to 8.** So to reach position `n`, pass full rows of nine. The numbers left over tell us how far along the next row we are. That is the last digit.

Which row are we on? The rows lost the nineties, just as each row lost its last number. So the rows come in nines too, and we can ask the same question again with the count of rows.

### Watch it on position 86

Watch the orange cells. The full nines at one step are what the next step splits.

<figure data-figure="digit-by-digit"></figure>

In step 2, nine rows are passed. The next row would be the nineties, but that row is gone. One full group with 0 rows left over gives the tens digit 0, so we land on 105 and not on 95.

In code, what is left over is `n % 9`. The number of full nines is `n // 9`, and it becomes the new `n`. Each digit is multiplied by its place, 1, 10, 100 and so on, and added to the result.

These are the digits of `n` written in **base nine**, the way of counting that has only the digits 0 to 8. The answer is those digits, read as an ordinary number.

### Why it is correct

Every digit we write is a remainder after dividing by 9, so it is at most 8. The answer never contains a 9.

No number is skipped or used twice. Each position splits into full nines and a remainder in only one way, so each position gets its own number. A larger position always gets a larger number, so the order is right as well.

### Two easy slips

The digits must be read back in base ten. If the places are worth 1, 9 and 81 instead, you only rebuild `n`: position 9 gives 9, and the right answer is 10.

If you count up instead, look at every digit. Checking only the last one keeps 90, so position 81 gives 90. The right answer is 100.

### Cost

Each step divides `n` by 9, so there is one step for each digit of the answer. That is O(log n) time, and six steps for the largest `n`. Only a few numbers are stored, so it is O(1) space.
